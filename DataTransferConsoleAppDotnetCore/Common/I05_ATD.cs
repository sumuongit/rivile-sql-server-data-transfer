using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataTransferConsoleAppDotnetCore.Common
{
    class I05_ATD
    {
		public string I05_KODAS_CH { get; set; }
		public decimal I05_EIL_NR { get; set; }
		public string I05_DOK_NR { get; set; }
		public DateTime I05_DATA_DOK { get; set; }
		public DateTime I05_DATA_MOK { get; set; }
		public DateTime I05_DATA_DSK { get; set; }
		public string I05_APR { get; set; }
		public decimal I05_SUMA { get; set; }
		public decimal I05_SUMA_DSK { get; set; }
		public decimal I05_SUMA_PLK { get; set; }
		public string I05_KODAS_SS { get; set; }
		public string I05_KODAS_VL { get; set; }
		public string I05_KODAS_VL_S { get; set; }
		public decimal I05_SUMA_VAL_DSK { get; set; }
		public decimal I05_KOEF { get; set; }
		public decimal I05_KOEF_S { get; set; }
		public decimal I05_SUMA_VAL { get; set; }
		public decimal I05_SUMA_VAL_S { get; set; }
		public string I05_KODAS_IS { get; set; }
		public string I05_KODAS_OS { get; set; }
		public string I05_KODAS_OS_C { get; set; }
		public string I05_KODAS_MS { get; set; }
		public string I05_USERIS { get; set; }
		public DateTime I05_R_DATE { get; set; }
		public string I05_ADDUSR { get; set; }
		public string I05_KODAS_KT { get; set; }
		public string I05_KODAS_K0 { get; set; }
		public decimal I05_SUMA_PER { get; set; }
	}

    class I05_ATD_Collection
    {        
        public int pagenumber { get; set; }       
        public List<I05_ATD> I05 { get; set; }
    }
}
