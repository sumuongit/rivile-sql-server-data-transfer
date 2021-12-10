using DataTransferConsoleAppDotnetCore.Utility;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataTransferConsoleAppDotnetCore.Common
{
    class I06_PARH
    {
        public string I06_KODAS_PO { get; set; }
        public decimal I06_OP_TIP { get; set; }
        public decimal I06_VAL_POZ { get; set; }
        public decimal I06_PVM_TIP { get; set; }
        public decimal I06_OP_STORNO { get; set; }
        public string I06_DOK_NR { get; set; }
        public DateTime I06_OP_DATA { get; set; }
        public DateTime I06_DOK_DATA { get; set; }
        public string I06_KODAS_MS { get; set; }
        public string I06_KODAS_KS { get; set; }
        public string I06_KODAS_SS { get; set; }
        public string I06_PAV { get; set; }
        public string I06_ADR { get; set; }
        public string I06_ATSTOVAS { get; set; }
        public string I06_KODAS_VS { get; set; }
        public string I06_PAV2 { get; set; }
        public string I06_ADR2 { get; set; }
        public string I06_ADR3 { get; set; }
        public string I06_KODAS_VL { get; set; }
        public string I06_KODAS_XS { get; set; }
        public string I06_KODAS_SS_P { get; set; }
        public string I06_PASTABOS { get; set; }
        public string I06_MOK_DOK { get; set; }
        public decimal I06_MOK_SUMA { get; set; }
        public string I06_KODAS_SS_M { get; set; }
        public decimal I06_SUMA_VAL { get; set; }
        public decimal I06_SUMA { get; set; }
        public decimal I06_SUMA_PVM { get; set; }
        public decimal I06_KURSAS { get; set; }
        public decimal I06_PERKELTA { get; set; }
        public string I06_ADDUSR { get; set; }
        public DateTime I06_R_DATE { get; set; }
        public string I06_USERIS { get; set; }
        public string I06_KODAS_AU { get; set; }
        public string I06_KODAS_SM { get; set; }
        public decimal I06_INTRASTAT { get; set; }
        public string I06_DOK_REG { get; set; }
        public string I06_KODAS_AK { get; set; }
        public decimal I06_SUMA_WK { get; set; }
        public string I06_KODAS_LS_1 { get; set; }
        public string I06_KODAS_LS_2 { get; set; }
        public string I06_KODAS_LS_3 { get; set; }
        public string I06_KODAS_LS_4 { get; set; }
        public decimal I06_VAL_POZ_PVM { get; set; }
        public decimal I06_PVM_VAL { get; set; }
        public decimal I06_WEB_POZ { get; set; }
        public string I06_WEB_ATAS { get; set; }
        public decimal I06_WEB_PERKELTA { get; set; }
        public decimal I06_WEB_PERKELTA_I { get; set; }
        public string I06_KODAS_ZN { get; set; }
        public decimal I06_BUSENA { get; set; }
        public string I06_APRASYMAS1 { get; set; }
        public string I06_APRASYMAS2 { get; set; }
        public string I06_APRASYMAS3 { get; set; }
        public decimal I06_ISAF { get; set; }
        public decimal i06_pvm_skol { get; set; }
        [JsonConverter(typeof(SingleValueArrayConverter<I07_PARD>))]
        public List<I07_PARD> I07 { get; set; }
    }

    class I06_PARH_Collection
    {        
        public int pagenumber { get; set; }       
        public List<I06_PARH> I06 { get; set; }
    }
}


