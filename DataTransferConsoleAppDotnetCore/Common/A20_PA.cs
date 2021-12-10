using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataTransferConsoleAppDotnetCore.Common
{
    class A20_PA
    {
		public string A20_KODAS_LO { get; set; }
		public decimal A20_EIL_NR { get; set; }
		public string A20_PAV { get; set; }
		public string A20_KODAS_BS { get; set; }
		public decimal A20_TIPAS { get; set; }
		public string A20_KODAS_LP { get; set; }
		public string A20_DOK_NR { get; set; }
		public string A20_KODAS_TB { get; set; }
		public string A20_KODAS_IS { get; set; }
		public string A20_KODAS_OS { get; set; }
		public DateTime A20_DATE_SP { get; set; }
		public DateTime A20_DATE_KR { get; set; }
		public string A20_MODUL { get; set; }
		public string A20_MODUL_NR { get; set; }
		public decimal A20_SUMA { get; set; }
		public decimal A20_LAIKAS { get; set; }
		public decimal A20_VIDUR { get; set; }
		public decimal A20_PERKELTA { get; set; }
		public DateTime A20_R_DATE { get; set; }
		public string A20_USERIS { get; set; }
	}

    class A20_PA_Collection
    {        
        public int pagenumber { get; set; }       
        public List<A20_PA> v_RGI_A20 { get; set; }
    }
}
