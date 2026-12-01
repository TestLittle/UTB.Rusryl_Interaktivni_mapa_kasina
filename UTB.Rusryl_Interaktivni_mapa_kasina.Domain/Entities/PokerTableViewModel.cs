namespace UTB.Rusryl_Interaktivni_mapa_kasina.Web.Areas.Admin.Controllers
{
    public class CardDto
    {
        public string Value { get; set; } = string.Empty;
        public string Suit { get; set; } = string.Empty;
        public bool IsFaceUp { get; set; } = true;
    }

    public class PokerOpponentDto
    {
        public string Name { get; set; } = string.Empty;
        public List<CardDto> Cards { get; set; } = new();
        public string HandName { get; set; } = string.Empty;
        public bool IsWinner { get; set; }
    }

    public class PokerTableViewModel
    {
        public List<CardDto> CommunityCards { get; set; } = new();
        public List<CardDto> PlayerCards { get; set; } = new();
        public List<PokerOpponentDto> Opponents { get; set; } = new();
        public int RevealedCommunityCardsCount { get; set; }
        public string RoundName { get; set; } = "Před flopem";
        public string NextActionText { get; set; } = "Otočit flop";
        public string PlayerHandName { get; set; } = string.Empty;
        public string ResultMessage { get; set; } = string.Empty;
        public bool IsPlayerWinner { get; set; }
        public bool ShowdownComplete { get; set; }
        public bool IsFolded { get; set; }

        public bool CanContinue => RevealedCommunityCardsCount < 5 && !IsFolded;
    }
}
