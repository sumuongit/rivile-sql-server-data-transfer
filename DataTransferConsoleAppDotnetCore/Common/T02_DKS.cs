using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataTransferConsoleAppDotnetCore.Common
{
	class T02_DKS
	{
		public string T02_KODAS_SS { get; set; }
		public decimal T02_METAI { get; set; }
		public string T02_KODAS_IS { get; set; }
		public string T02_KODAS_OS { get; set; }
		public string T02_KODAS_OS_C { get; set; }
		public string T02_SERIJA { get; set; }
		public decimal T02_DEB_01 { get; set; }
		public decimal T02_CRE_01 { get; set; }
		public decimal T02_DEB_02 { get; set; }
		public decimal T02_CRE_02 { get; set; }
		public decimal T02_DEB_03 { get; set; }
		public decimal T02_CRE_03 { get; set; }
		public decimal T02_DEB_04 { get; set; }
		public decimal T02_CRE_04 { get; set; }
		public decimal T02_DEB_05 { get; set; }
		public decimal T02_CRE_05 { get; set; }
		public decimal T02_DEB_06 { get; set; }
		public decimal T02_CRE_06 { get; set; }
		public decimal T02_DEB_07 { get; set; }
		public decimal T02_CRE_07 { get; set; }
		public decimal T02_DEB_08 { get; set; }
		public decimal T02_CRE_08 { get; set; }
		public decimal T02_DEB_09 { get; set; }
		public decimal T02_CRE_09 { get; set; }
		public decimal T02_DEB_10 { get; set; }
		public decimal T02_CRE_10 { get; set; }
		public decimal T02_DEB_11 { get; set; }
		public decimal T02_CRE_11 { get; set; }
		public decimal T02_DEB_12 { get; set; }
		public decimal T02_CRE_12 { get; set; }
		public string T02_USERIS { get; set; }
		public DateTime T02_R_DATE { get; set; }
		public string T02_ID { get; set; }
		public decimal T02_EIL_NR { get; set; }
		public string T02_KODAS_SM { get; set; }
		public string T02_DIM01 { get; set; }
		public string T02_DIM02 { get; set; }
		public string T02_DIM03 { get; set; }
		public string T02_DIM04 { get; set; }
		public string T02_DIM05 { get; set; }
		public string T02_DIM06 { get; set; }
		public string T02_DIM07 { get; set; }
		public string T02_DIM08 { get; set; }
		public string T02_DIM09 { get; set; }
		public string T02_DIM10 { get; set; }
		public string T02_DIM11 { get; set; }
		public string T02_DIM12 { get; set; }
		public string T02_DIM13 { get; set; }
		public string T02_DIM14 { get; set; }
		public string T02_DIM15 { get; set; }
	}

    class T02_DKS_Collection
    {        
        public int pagenumber { get; set; }       
        public List<T02_DKS> v_RGI_T02 { get; set; }
    }
}
