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
    public class Blackjack : Controller
    {
        private const string BlackjackGameSessionKey = "BlackjackGame";
        private readonly IAccountService _accountService;

        public Blackjack(IAccountService accountService)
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
            return View("BlackjackManager", game);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Hit()
        {
            var game = LoadGame() ?? CreateNewGame();
            if (game.IsPlayerTurn && !game.IsGameOver && game.PlayerScore < 21 && game.RemainingCards.Count > 0)
            {
                var card = game.RemainingCards[0];
                game.RemainingCards.RemoveAt(0);
                game.PlayerCards.Add(card);

                if (game.PlayerScore > 21)
                {
                    game.IsPlayerTurn = false;
                    game.IsGameOver = true;
                    RevealDealerCards(game);
                    game.RoundResult = "Hráč překročil 21 a prohrál. Vyhrál dealer.";
                    game.StatusMessage = $"Byla rozdána karta {card.Value} {card.Suit}. Hráč má {game.PlayerScore} bodů.";
                    game.BetPlaced = 0;
                }
                else
                {
                    game.StatusMessage = $"Byla rozdána karta {card.Value} {card.Suit}. Hráč má {game.PlayerScore} bodů.";
                }
            }
            else if (game.RemainingCards.Count == 0)
            {
                game.StatusMessage = "V balíčku už nejsou žádné karty.";
            }

            SaveGame(game);
            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Stand()
        {
            var game = LoadGame() ?? CreateNewGame();
            if (game.IsPlayerTurn && !game.IsGameOver)
            {
                game.IsPlayerTurn = false;
                RevealDealerCards(game);

                while (BlackjackTableViewModel.GetHandValue(game.DealerCards) < 17 && game.RemainingCards.Count > 0)
                {
                    game.DealerCards.Add(game.RemainingCards[0]);
                    game.RemainingCards.RemoveAt(0);
                }

                var playerScore = game.PlayerScore;
                var dealerScore = BlackjackTableViewModel.GetHandValue(game.DealerCards);
                game.RoundResult = dealerScore > 21
                    ? "Dealer překročil 21 a prohrál. Vyhrál hráč!"
                    : playerScore > dealerScore
                        ? "Hráč je blíže 21. Vyhrál hráč!"
                        : playerScore == dealerScore
                            ? "Oba jsou stejně blízko 21. Remíza."
                            : "Dealer je blíže 21. Vyhrál dealer.";
                game.IsGameOver = true;
                game.StatusMessage = $"Hráč: {playerScore} bodů. Dealer: {dealerScore} bodů.";
                if (game.BetPlaced > 0)
                {
                    var payout = dealerScore > 21 || playerScore > dealerScore
                        ? game.BetPlaced * 2
                        : playerScore == dealerScore
                            ? game.BetPlaced
                            : 0;
                    await _accountService.UpdateUserBalance(User.Identity?.Name ?? string.Empty, payout);
                    game.BetPlaced = 0;
                    game.Balance = (await _accountService.GetUserBalance(User.Identity?.Name ?? string.Empty)) ?? 0;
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
            if (game.BetPlaced > 0)
            {
                game.StatusMessage = "Sázka na tuto handu již byla vsazena.";
            }
            else
            {
                var balance = (await _accountService.GetUserBalance(User.Identity?.Name ?? string.Empty)) ?? 0;
                if (betAmount <= 0 || betAmount > balance)
                {
                    game.StatusMessage = $"Zadejte částku mezi 1 a {balance} žetony.";
                }
                else
                {
                    await _accountService.UpdateUserBalance(User.Identity?.Name ?? string.Empty, -betAmount);
                    game.BetPlaced = betAmount;
                    game.BetAmount = betAmount;
                    game.Balance = (await _accountService.GetUserBalance(User.Identity?.Name ?? string.Empty)) ?? 0;
                    game.StatusMessage = $"Vsadili jste {betAmount} žetonů.";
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

        private BlackjackTableViewModel? LoadGame()
        {
            var json = HttpContext.Session.GetString(BlackjackGameSessionKey);
            return json == null ? null : JsonSerializer.Deserialize<BlackjackTableViewModel>(json);
        }

        private void SaveGame(BlackjackTableViewModel game)
        {
            HttpContext.Session.SetString(BlackjackGameSessionKey, JsonSerializer.Serialize(game));
        }

        private static void RevealDealerCards(BlackjackTableViewModel game)
        {
            foreach (var card in game.DealerCards)
            {
                card.IsFaceUp = true;
            }
        }

        private static BlackjackTableViewModel CreateNewGame()
        {
            string[] suits = ["Hearts", "Diamonds", "Clubs", "Spades"];
            string[] values = ["2", "3", "4", "5", "6", "7", "8", "9", "10", "J", "Q", "K", "A"];
            var deck = suits
                .SelectMany(suit => values.Select(value => new BlackjackCardDto { Value = value, Suit = suit }))
                .ToList();

            for (var i = deck.Count - 1; i > 0; i--)
            {
                var swapIndex = RandomNumberGenerator.GetInt32(i + 1);
                (deck[i], deck[swapIndex]) = (deck[swapIndex], deck[i]);
            }

            var game = new BlackjackTableViewModel
            {
                PlayerCards = deck.Take(2).ToList(),
                DealerCards = deck.Skip(2).Take(2).ToList(),
                RemainingCards = deck.Skip(4).ToList(),
                StatusMessage = "Hra začala. Rozhodněte se, zda chcete další kartu, nebo stát."
            };
            game.DealerCards[1].IsFaceUp = false;
            return game;
        }
    }
}
