using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataTransferConsoleAppDotnetCore.Common
{
    class I17_VPRO
    {
		public string I17_KODAS_IS { get; set; }
		public string I17_KODAS_PS { get; set; }
		public string I17_KODAS_OS { get; set; }
		public string I17_SERIJA { get; set; }
		public string I17_KODAS_US_A { get; set; }
		public string I17_KODAS_US { get; set; }
		public decimal I17_FRAKCIJA { get; set; }
		public decimal I17_KIEKIS { get; set; }
		public decimal I17_ATIDUOTA { get; set; }
		public decimal I17_REZERVAS { get; set; }
		public decimal I17_PARD_UZS { get; set; }
		public decimal I17_PIRK_UZS { get; set; }
		public decimal I17_SUMA { get; set; }
		public decimal I17_P_PIR_K { get; set; }
		public DateTime I17_P_PIR_D { get; set; }
		public decimal I17_P_PAR_K { get; set; }
		public DateTime I17_P_PAR_D { get; set; }
		public decimal I17_VID_UZS { get; set; }
		public decimal I17_REIKALAVIMAS { get; set; }
		public decimal I17_KELYJE { get; set; }
		public decimal I17_KAINA { get; set; }
		public string I17_USERIS { get; set; }
		public string I17_ADDUSR { get; set; }
		public DateTime I17_R_DATE { get; set; }
	}

    class I17_VPRO_Collection
    {        
        public int pagenumber { get; set; }       
        public List<I17_VPRO> I17 { get; set; }
    }
}
