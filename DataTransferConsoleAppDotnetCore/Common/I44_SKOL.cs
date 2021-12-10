using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataTransferConsoleAppDotnetCore.Common
{
    class I44_SKOL
    {
        public string I44_MODUL { get; set; }
        public string I44_KODAS_OP { get; set; }
        public decimal I44_EIL_NR { get; set; }
        public decimal I44_TIPAS { get; set; }
        public string I44_DOK_NR { get; set; }
        public string I44_KODAS_KS { get; set; }
        public string I44_KODAS_MS { get; set; }
        public string I44_KODAS_IS { get; set; }
        public string I44_KODAS_OS { get; set; }
        public string I44_KODAS_OS_C { get; set; }
        public string I44_KODAS_SS { get; set; }
        public DateTime I44_DATA_DOK { get; set; }
        public DateTime I44_DATA_MOK { get; set; }
        public DateTime I44_DATA_DSK { get; set; }
        public decimal I44_DSK_PROC { get; set; }
        public decimal I44_SUMA_DB { get; set; }
        public decimal I44_SUMA_CR { get; set; }
        public string I44_KODAS_VL { get; set; }
        public decimal I44_SUMA_DB_VL { get; set; }
        public decimal I44_SUMA_CR_VL { get; set; }
        public decimal I44_SUMA_PLK { get; set; }
        public decimal I44_SAVIKAINA { get; set; }
        public decimal I44_PVM { get; set; }
        public string I44_PASTABOS { get; set; }
        public string I44_ADDUSR { get; set; }
        public DateTime I44_R_DATE { get; set; }
        public string I44_USERIS { get; set; }
        public string I44_KODAS_KT { get; set; }
        public string I44_KODAS_K0 { get; set; }
    }

    class I44_SKOL_Collection
    {        
        public int pagenumber { get; set; }       
        public List<I44_SKOL> I44 { get; set; }
    }
}
