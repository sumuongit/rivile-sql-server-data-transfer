using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataTransferConsoleAppDotnetCore.Common
{
    class T03_SDOK
    {
		public string T03_KODAS_KS { get; set; }
		public string T03_DOK_NR { get; set; }
		public DateTime T03_DATA_MOK { get; set; }
		public string T03_KODAS_VL { get; set; }
		public DateTime T03_DATA_DOK { get; set; }
		public DateTime T03_DATA_DSK { get; set; }
		public decimal T03_SUMA_DB_VL { get; set; }
		public decimal T03_SUMA_CR_VL { get; set; }
		public decimal T03_SUMA_DB { get; set; }
		public decimal T03_SUMA_CR { get; set; }
		public decimal T03_DSK_PROC { get; set; }
		public decimal T03_SUMA_PLK { get; set; }
		public string T03_USERIS { get; set; }
		public DateTime T03_R_DATE { get; set; }
	}

    class T03_SDOK_Collection
    {        
        public int pagenumber { get; set; }       
        public List<T03_SDOK> T03 { get; set; }
    }
}
