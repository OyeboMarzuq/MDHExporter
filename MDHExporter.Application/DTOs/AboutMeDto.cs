using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MDHExporter.Application.DTOs
{
    public class AboutMeDto
    {
        public HeaderDto? header { get; set; }

        public List<ProfileDetailDto>? details { get; set; }
    }
}
