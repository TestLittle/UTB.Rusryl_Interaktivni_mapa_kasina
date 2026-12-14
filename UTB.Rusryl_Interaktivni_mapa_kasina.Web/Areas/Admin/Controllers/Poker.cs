using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Cryptography;
using System.Text.Json;
using UTB.Rusryl_Interaktivni_mapa_kasina.Application.Abstraction;
using UTB.Rusryl_Interaktivni_mapa_kasina.Application.ViewModels;
using UTB.Rusryl_Interaktivni_mapa_kasina.Domain.Enums;

namespace UTB.Rusryl_Interaktivni_mapa_kasina.Web.Areas.Admin.Controllers
{
    [Area(nameof(Admin))]
    [Authorize(Roles = nameof(Roles.Admin) + ", " + nameof(Roles.LoggedUser))]
    public class Poker : Controller
    {
        private const string PokerGameSessionKey = "PokerGame";
        private readonly IAccountService _accountService;

        public Poker(IAccountService accountService)
        {
            _accountService = accountService;
        }

        public async Task<IActionResult> Index()
        {
            var game = LoadGame();
            if (game == null)
            {
                game = CreateNewGame();
                SaveGame(game);
            }

            game.Balance = (await _accountService.GetUserBalance(User.Identity?.Name ?? string.Empty)) ?? 0;
            SaveGame(game);
            return View("PokerManager", game);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Continue()
        {
            var game = LoadGame() ?? CreateNewGame();
            if (game.RevealedCommunityCardsCount < 5)
            {
                game.RevealedCommunityCardsCount = game.RevealedCommunityCardsCount == 0
                    ? 3
                    : game.RevealedCommunityCardsCount + 1;

                for (var i = 0; i < game.CommunityCards.Count; i++)
                {
                    game.CommunityCards[i].IsFaceUp = i < game.RevealedCommunityCardsCount;
                }

                game.RoundName = game.RevealedCommunityCardsCount switch
                {
                    3 => "Flop",
                    4 => "Turn",
                    _ => "Showdown"
                };
                game.NextActionText = game.RevealedCommunityCardsCount switch
                {
                    3 => "Otočit turn",
                    4 => "Otočit river",
                    _ => "Hotovo"
                };

                if (game.RevealedCommunityCardsCount == 5)
                {
                    CompleteShowdown(game);

                    if (game.BetPlaced > 0)
                    {
                        var payout = game.IsPlayerWinner
                            ? game.BetPlaced * 2
                            : game.IsTie
                                ? game.BetPlaced
                                : 0;
                        await _accountService.UpdateUserBalance(User.Identity?.Name ?? string.Empty, payout);
                        game.BetPlaced = 0;
                        game.Balance = (await _accountService.GetUserBalance(User.Identity?.Name ?? string.Empty)) ?? 0;
                    }
                }
            }

            SaveGame(game);
            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> PlaceBet(double betAmount)
        {
            var game = LoadGame() ?? CreateNewGame();
            if (!game.CanBet)
            {
                game.ResultMessage = "V této fázi už nelze navyšovat sázku.";
            }
            else
            {
                var username = User.Identity?.Name ?? string.Empty;
                var balance = (await _accountService.GetUserBalance(username)) ?? 0;
                if (betAmount <= 0 || betAmount > balance)
                {
                    game.ResultMessage = $"Zadejte částku mezi 1 a {balance} žetony.";
                }
                else
                {
                    var updated = await _accountService.UpdateUserBalance(username, -betAmount);
                    if (updated)
                    {
                        game.BetPlaced += betAmount;
                        game.BetInCurrentRound = betAmount;
                        game.BetAmount = betAmount;
                        game.Balance = (await _accountService.GetUserBalance(username)) ?? 0;
                        game.ResultMessage = $"V tomto kole jste navýšili sázku o {betAmount} žetonů. Celkem je vsazeno {game.BetPlaced}.";
                    }
                    else
                    {
                        game.ResultMessage = "Sázku se nepodařilo odečíst ze zůstatku.";
                    }
                }
            }

            SaveGame(game);
            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Fold()
        {
            var game = LoadGame() ?? CreateNewGame();
            if (game.CanContinue)
            {
                game.IsFolded = true;
                game.RoundName = "Fold — odkryté karty";
                game.NextActionText = string.Empty;
                game.ResultMessage = "Vzdal jsi handu. Vítězí soupeři.";
                game.RevealedCommunityCardsCount = game.CommunityCards.Count;

                foreach (var card in game.CommunityCards)
                {
                    card.IsFaceUp = true;
                }

                foreach (var opponent in game.Opponents)
                {
                    foreach (var card in opponent.Cards)
                    {
                        card.IsFaceUp = true;
                    }
                }
            }

            SaveGame(game);
            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult NewGame()
        {
            SaveGame(CreateNewGame());
            return RedirectToAction(nameof(Index));
        }

        private PokerTableViewModel? LoadGame()
        {
            var json = HttpContext.Session.GetString(PokerGameSessionKey);
            return json == null ? null : JsonSerializer.Deserialize<PokerTableViewModel>(json);
        }

        private void SaveGame(PokerTableViewModel game)
        {
            HttpContext.Session.SetString(PokerGameSessionKey, JsonSerializer.Serialize(game));
        }

        private static PokerTableViewModel CreateNewGame()
        {
            string[] suits = ["Hearts", "Diamonds", "Clubs", "Spades"];
            string[] values = ["2", "3", "4", "5", "6", "7", "8", "9", "10", "J", "Q", "K", "A"];
            var deck = suits
                .SelectMany(suit => values.Select(value => new CardDto { Value = value, Suit = suit }))
                .ToList();

            for (var i = deck.Count - 1; i > 0; i--)
            {
                var swapIndex = RandomNumberGenerator.GetInt32(i + 1);
                (deck[i], deck[swapIndex]) = (deck[swapIndex], deck[i]);
            }

            var game = new PokerTableViewModel
            {
                PlayerCards = deck.Take(2).ToList(),
                Opponents = Enumerable.Range(1, 3).Select(index => new PokerOpponentDto
                {
                    Name = $"Hráč {index}",
                    Cards = deck.Skip(2 + (index - 1) * 2).Take(2).Select(card => new CardDto
                    {
                        Value = card.Value,
                        Suit = card.Suit,
                        IsFaceUp = false
                    }).ToList()
                }).ToList(),
                CommunityCards = deck.Skip(8).Take(5).Select(card => new CardDto
                {
                    Value = card.Value,
                    Suit = card.Suit,
                    IsFaceUp = false
                }).ToList(),
                RevealedCommunityCardsCount = 0,
                RoundName = "Před flopem",
                NextActionText = "Otočit flop"
            };

            return game;
        }

        private static void CompleteShowdown(PokerTableViewModel game)
        {
            foreach (var opponent in game.Opponents)
            {
                foreach (var card in opponent.Cards)
                {
                    card.IsFaceUp = true;
                }
            }

            var hands = new List<(string Name, PokerOpponentDto? Opponent, HandScore Score)>
            {
                ("Ty", null, EvaluateHand(game.PlayerCards.Concat(game.CommunityCards)))
            };

            hands.AddRange(game.Opponents.Select(opponent =>
                (opponent.Name, (PokerOpponentDto?)opponent, EvaluateHand(opponent.Cards.Concat(game.CommunityCards)))));

            var bestScore = hands.Select(hand => hand.Score).Max()!;
            var winners = hands.Where(hand => hand.Score.CompareTo(bestScore) == 0).ToList();
            game.ShowdownComplete = true;
            game.PlayerHandName = hands[0].Score.Name;
            game.IsTie = winners.Count > 1 && winners.Any(hand => hand.Opponent == null);
            game.IsPlayerWinner = winners.Any(hand => hand.Opponent == null);

            foreach (var hand in hands.Where(hand => hand.Opponent != null))
            {
                hand.Opponent!.HandName = hand.Score.Name;
                hand.Opponent.IsWinner = winners.Contains(hand);
            }

            var winnerNames = string.Join(", ", winners.Select(hand => hand.Name));
            game.ResultMessage = winners.Count == 1
                ? $"Vítězí {winnerNames} s kombinací {bestScore.Name}."
                : $"Remíza! Vítězové: {winnerNames}, kombinace {bestScore.Name}.";
        }

        private static HandScore EvaluateHand(IEnumerable<CardDto> cards)
        {
            var hand = cards.ToList();
            HandScore? best = null;

            for (var a = 0; a < hand.Count - 4; a++)
            for (var b = a + 1; b < hand.Count - 3; b++)
            for (var c = b + 1; c < hand.Count - 2; c++)
            for (var d = c + 1; d < hand.Count - 1; d++)
            for (var e = d + 1; e < hand.Count; e++)
            {
                var score = EvaluateFiveCards([hand[a], hand[b], hand[c], hand[d], hand[e]]);
                if (best == null || score.CompareTo(best) > 0)
                {
                    best = score;
                }
            }

            return best ?? throw new InvalidOperationException("Pro vyhodnocení pokerové kombinace je potřeba alespoň pět karet.");
        }

        private static HandScore EvaluateFiveCards(IReadOnlyCollection<CardDto> cards)
        {
            var ranks = cards.Select(card => card.Value switch
            {
                "A" => 14,
                "K" => 13,
                "Q" => 12,
                "J" => 11,
                _ => int.Parse(card.Value)
            }).OrderByDescending(rank => rank).ToList();
            var groups = ranks.GroupBy(rank => rank)
                .Select(group => (Rank: group.Key, Count: group.Count()))
                .OrderByDescending(group => group.Count)
                .ThenByDescending(group => group.Rank)
                .ToList();
            var flush = cards.Select(card => card.Suit).Distinct().Count() == 1;
            var straightHigh = GetStraightHighCard(ranks);

            if (flush && straightHigh > 0)
            {
                return new HandScore(8, [straightHigh], straightHigh == 14 ? "Královská barva" : "Postupka v barvě");
            }
            if (groups[0].Count == 4)
            {
                return new HandScore(7, [groups[0].Rank, groups[1].Rank], "Čtveřice");
            }
            if (groups[0].Count == 3 && groups[1].Count == 2)
            {
                return new HandScore(6, [groups[0].Rank, groups[1].Rank], "Full house");
            }
            if (flush)
            {
                return new HandScore(5, ranks, "Barva");
            }
            if (straightHigh > 0)
            {
                return new HandScore(4, [straightHigh], "Postupka");
            }
            if (groups[0].Count == 3)
            {
                return new HandScore(3, [groups[0].Rank, .. groups.Skip(1).Select(group => group.Rank).OrderByDescending(rank => rank)], "Trojice");
            }
            if (groups[0].Count == 2 && groups[1].Count == 2)
            {
                return new HandScore(2, [groups[0].Rank, groups[1].Rank, groups[2].Rank], "Dva páry");
            }
            if (groups[0].Count == 2)
            {
                return new HandScore(1, [groups[0].Rank, .. groups.Skip(1).Select(group => group.Rank).OrderByDescending(rank => rank)], "Pár");
            }

            return new HandScore(0, ranks, "Vysoká karta");
        }

        private static int GetStraightHighCard(IReadOnlyCollection<int> ranks)
        {
            var uniqueRanks = ranks.Distinct().OrderByDescending(rank => rank).ToList();
            if (uniqueRanks.Contains(14))
            {
                uniqueRanks.Add(1);
            }

            for (var i = 0; i <= uniqueRanks.Count - 5; i++)
            {
                if (uniqueRanks[i] - uniqueRanks[i + 4] == 4)
                {
                    return uniqueRanks[i];
                }
            }

            return 0;
        }

        private sealed class HandScore : IComparable<HandScore>
        {
            private readonly int _category;
            private readonly IReadOnlyList<int> _tieBreak;

            public HandScore(int category, IReadOnlyList<int> tieBreak, string name)
            {
                _category = category;
                _tieBreak = tieBreak;
                Name = name;
            }

            public string Name { get; }

            public int CompareTo(HandScore? other)
            {
                if (other == null)
                {
                    return 1;
                }

                var categoryComparison = _category.CompareTo(other._category);
                if (categoryComparison != 0)
                {
                    return categoryComparison;
                }

                for (var i = 0; i < Math.Max(_tieBreak.Count, other._tieBreak.Count); i++)
                {
                    var first = i < _tieBreak.Count ? _tieBreak[i] : 0;
                    var second = i < other._tieBreak.Count ? other._tieBreak[i] : 0;
                    var comparison = first.CompareTo(second);
                    if (comparison != 0)
                    {
                        return comparison;
                    }
                }

                return 0;
            }
        }
    }
}
