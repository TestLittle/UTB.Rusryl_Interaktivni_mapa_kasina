using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;
using UTB.Rusryl_Interaktivni_mapa_kasina.Domain.Entities;
using UTB.Rusryl_Interaktivni_mapa_kasina.Domain.Validations;

namespace UTB.Rusryl_Interaktivni_mapa_kasina.Application.ViewModels
{
    public class UserLocationViewModel
    {
        [Required]
        [StringLength(100)]
        [FirstLetterUppercase]
        public string Name { get; set; }
        [Required]
        public string ImageSrc { get; set; }
        [Required]
        [FirstLetterUppercase]
        public string Address { get; set; }
        public double Longitude { get; set; }
        public double Latitude { get; set; }

        [ForeignKey(nameof(LocationKind))]
        public int LocationKindId { get; set; }
        public LocationKind? LocationKind { get; set; }
    }
}
