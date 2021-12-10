using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataTransferConsoleAppDotnetCore.Common
{
    class I03_DKD
    {
		public string I03_KODAS_ZS { get; set; }
		public string I03_KODAS_DH { get; set; }
		public decimal I03_EIL_NR { get; set; }
		public string I03_KODAS_SSD { get; set; }
		public string I03_KODAS_SSC { get; set; }
		public decimal I03_VAL_SUMD { get; set; }
		public decimal I03_VAL_SUMC { get; set; }
		public decimal I03_SUMA { get; set; }
		public string I03_KODAS_IS { get; set; }
		public string I03_KODAS_OS { get; set; }
		public string I03_KODAS_OS_S { get; set; }
		public string I03_SERIJA { get; set; }
		public string I03_ADDUSR { get; set; }
		public string I03_USERIS { get; set; }
		public DateTime I03_R_DATE { get; set; }
		public string I03_DIM01 { get; set; }
		public string I03_DIM02 { get; set; }
		public string I03_DIM03 { get; set; }
		public string I03_DIM04 { get; set; }
		public string I03_DIM05 { get; set; }
		public string I03_DIM06 { get; set; }
		public string I03_DIM07 { get; set; }
		public string I03_DIM08 { get; set; }
		public string I03_DIM09 { get; set; }
		public string I03_DIM10 { get; set; }
		public string I03_DIM11 { get; set; }
		public string I03_DIM12 { get; set; }
		public string I03_DIM13 { get; set; }
		public string I03_DIM14 { get; set; }
		public string I03_DIM15 { get; set; }
	}

    class I03_DKD_Collection
    {        
        public int pagenumber { get; set; }       
        public List<I03_DKD> v_RGI_I03 { get; set; }
    }
}
