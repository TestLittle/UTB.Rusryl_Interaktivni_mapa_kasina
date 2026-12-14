namespace UTB.Rusryl_Interaktivni_mapa_kasina.Domain.Entities
{
    public class MarkerModel
    {
        public int Id { get; set; }
        public string Title { get; set; }
        public string Type { get; set; }
        public string Kind { get; set; }
        public double Longitude { get; set; }
        public double Latitude { get; set; }
        public bool Visited { get; set; }
    }
}
