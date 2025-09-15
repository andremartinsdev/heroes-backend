using System.ComponentModel.DataAnnotations.Schema;

namespace Domain
{
    [Table("hero_power")]
    public class HeroPowerDomain
    {
        [Column("hero_id")]
        public int HeroId { get; set; }

        public HeroDomain Hero { get; set; } = null!;

        [Column("power_id")]
        public int PowerId { get; set; }

        public PowerDomain Power { get; set; } = null!;
    }
}
