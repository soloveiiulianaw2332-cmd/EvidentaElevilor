namespace EvidentaElevilor.Models
{
    public class ElevCurs
    {
        public int ElevId { get; set; }

        public Elev Elev { get; set; } = null!;

        public int CursId { get; set; }

        public Curs Curs { get; set; } = null!;
    }
}