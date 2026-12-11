using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using UTB.Rusryl_Interaktivni_mapa_kasina.Domain.Entities;
using UTB.Rusryl_Interaktivni_mapa_kasina.Domain.Entities.Interfaces;

namespace UTB.Rusryl_Interaktivni_mapa_kasina.Application.ViewModels
{
    public class UserCommentViewModel
    {
        [Required]
        [StringLength(255)]
        public string Content { get; set; }
        [DatabaseGenerated(DatabaseGeneratedOption.Computed)]
        public DateTime DateAndTime { get; protected set; }

        [ForeignKey(nameof(Location))]
        public int LocationId { get; set; }
        public Location? Location { get; set; }
    }
}
