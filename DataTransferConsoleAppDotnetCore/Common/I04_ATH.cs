using DataTransferConsoleAppDotnetCore.Utility;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataTransferConsoleAppDotnetCore.Common
{
	class I04_ATH
	{
		public string I04_KODAS_CH { get; set; }
		public string I04_DOK_NR { get; set; }
		public decimal I04_OP_RUSIS { get; set; }
		public decimal I04_OP_TIPAS { get; set; }
		public decimal I04_OP_STORNO { get; set; }
		public DateTime I04_OP_DATA { get; set; }
		public string I04_KODAS_SS { get; set; }
		public decimal I04_MOKETOJAS { get; set; }
		public string I04_KODAS_KS { get; set; }
		public string I04_PAV { get; set; }
		public string I04_ADR { get; set; }
		public string I04_ATSTOVAS { get; set; }
		public string I04_KODAS_VS { get; set; }
		public decimal I04_SUMA { get; set; }
		public decimal I04_SUMA_DSK { get; set; }
		public decimal I04_SUMA_PLK { get; set; }
		public string I04_PASTABOS { get; set; }
		public decimal I04_PERKELTA { get; set; }
		public decimal I04_IMP_EXP { get; set; }
		public string I04_KODAS_VL { get; set; }
		public decimal I04_SUMA_VAL { get; set; }
		public decimal I04_KOEF { get; set; }
		public string I04_USERIS { get; set; }
		public DateTime I04_R_DATE { get; set; }
		public string I04_ADDUSR { get; set; }
		public string I04_KODAS_SM { get; set; }
		public string I04_APRASYMAS { get; set; }
		public decimal I04_SUMA_PER { get; set; }
		public decimal I04_SUMA_WK { get; set; }
		public string I04_KODAS_LS_1 { get; set; }
		public string I04_KODAS_LS_2 { get; set; }
		public string I04_KODAS_LS_3 { get; set; }
		public string I04_KODAS_LS_4 { get; set; }
		public string I04_KODAS_ZN { get; set; }
		public decimal I04_BUSENA { get; set; }
		[JsonConverter(typeof(SingleValueArrayConverter<I05_ATD>))]
		public List<I05_ATD> I05 { get; set; }
	}

	class I04_ATH_Collection
	{
		public int pagenumber { get; set; }
		public List<I04_ATH> I04 { get; set; }
	}
}
