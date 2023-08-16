using DLLalimentos;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace alimentos.Pruebas
{
    public partial class RevisionExpress : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {

        }
        private class DatoRevisionExpress
        {
            public string folio { get; set; }
            public int idProveedor_Abarrote { get; set; }
            public int idProveedor_Carne { get; set; }
            public int idProveedor_FrutaVerdura { get; set; }
            public int idProveedor_Desechable { get; set; }
            public int idProveedor_Agua { get; set; }
            public int idProveedor_Tortilla { get; set; }
            public int idProveedor_Platillo { get; set; }
        }
        protected void btnExpress_Click(object sender, EventArgs e)
        {
            List<DatoRevisionExpress> solicitudesARevisar = new List<DatoRevisionExpress>() {

                   new DatoRevisionExpress (){ folio ="035/0400", idProveedor_Abarrote = 22, idProveedor_Carne = 22, idProveedor_FrutaVerdura = 22, idProveedor_Desechable = 22, idProveedor_Agua = 22, idProveedor_Platillo = 22, idProveedor_Tortilla = 22 },
new DatoRevisionExpress (){ folio ="035/0401", idProveedor_Abarrote = 22, idProveedor_Carne = 22, idProveedor_FrutaVerdura = 22, idProveedor_Desechable = 22, idProveedor_Agua = 22, idProveedor_Platillo = 22, idProveedor_Tortilla = 22 },
new DatoRevisionExpress (){ folio ="035/0402", idProveedor_Abarrote = 22, idProveedor_Carne = 22, idProveedor_FrutaVerdura = 22, idProveedor_Desechable = 22, idProveedor_Agua = 22, idProveedor_Platillo = 22, idProveedor_Tortilla = 22 },
new DatoRevisionExpress (){ folio ="035/0404", idProveedor_Abarrote = 22, idProveedor_Carne = 22, idProveedor_FrutaVerdura = 22, idProveedor_Desechable = 22, idProveedor_Agua = 22, idProveedor_Platillo = 22, idProveedor_Tortilla = 22 },
new DatoRevisionExpress (){ folio ="036/0395", idProveedor_Abarrote = 22, idProveedor_Carne = 22, idProveedor_FrutaVerdura = 22, idProveedor_Desechable = 22, idProveedor_Agua = 22, idProveedor_Platillo = 22, idProveedor_Tortilla = 22 },
new DatoRevisionExpress (){ folio ="036/0396", idProveedor_Abarrote = 22, idProveedor_Carne = 22, idProveedor_FrutaVerdura = 22, idProveedor_Desechable = 22, idProveedor_Agua = 22, idProveedor_Platillo = 22, idProveedor_Tortilla = 22 },
new DatoRevisionExpress (){ folio ="036/0397", idProveedor_Abarrote = 22, idProveedor_Carne = 22, idProveedor_FrutaVerdura = 22, idProveedor_Desechable = 22, idProveedor_Agua = 22, idProveedor_Platillo = 22, idProveedor_Tortilla = 22 },
new DatoRevisionExpress (){ folio ="090/0409", idProveedor_Abarrote = 22, idProveedor_Carne = 22, idProveedor_FrutaVerdura = 22, idProveedor_Desechable = 22, idProveedor_Agua = 22, idProveedor_Platillo = 22, idProveedor_Tortilla = 22 },
new DatoRevisionExpress (){ folio ="090/0410", idProveedor_Abarrote = 22, idProveedor_Carne = 22, idProveedor_FrutaVerdura = 22, idProveedor_Desechable = 22, idProveedor_Agua = 22, idProveedor_Platillo = 22, idProveedor_Tortilla = 22 },
new DatoRevisionExpress (){ folio ="090/0411", idProveedor_Abarrote = 22, idProveedor_Carne = 22, idProveedor_FrutaVerdura = 22, idProveedor_Desechable = 22, idProveedor_Agua = 22, idProveedor_Platillo = 22, idProveedor_Tortilla = 22 },
new DatoRevisionExpress (){ folio ="090/0412", idProveedor_Abarrote = 22, idProveedor_Carne = 22, idProveedor_FrutaVerdura = 22, idProveedor_Desechable = 22, idProveedor_Agua = 22, idProveedor_Platillo = 22, idProveedor_Tortilla = 22 },
new DatoRevisionExpress (){ folio ="101/0230", idProveedor_Abarrote = 22, idProveedor_Carne = 22, idProveedor_FrutaVerdura = 22, idProveedor_Desechable = 22, idProveedor_Agua = 22, idProveedor_Platillo = 22, idProveedor_Tortilla = 22 },
new DatoRevisionExpress (){ folio ="101/0231", idProveedor_Abarrote = 22, idProveedor_Carne = 22, idProveedor_FrutaVerdura = 22, idProveedor_Desechable = 22, idProveedor_Agua = 22, idProveedor_Platillo = 22, idProveedor_Tortilla = 22 },
new DatoRevisionExpress (){ folio ="101/0232", idProveedor_Abarrote = 22, idProveedor_Carne = 22, idProveedor_FrutaVerdura = 22, idProveedor_Desechable = 22, idProveedor_Agua = 22, idProveedor_Platillo = 22, idProveedor_Tortilla = 22 },
new DatoRevisionExpress (){ folio ="101/0233", idProveedor_Abarrote = 22, idProveedor_Carne = 22, idProveedor_FrutaVerdura = 22, idProveedor_Desechable = 22, idProveedor_Agua = 22, idProveedor_Platillo = 22, idProveedor_Tortilla = 22 },
new DatoRevisionExpress (){ folio ="101/0234", idProveedor_Abarrote = 22, idProveedor_Carne = 22, idProveedor_FrutaVerdura = 22, idProveedor_Desechable = 22, idProveedor_Agua = 22, idProveedor_Platillo = 22, idProveedor_Tortilla = 22 },
new DatoRevisionExpress (){ folio ="101/0235", idProveedor_Abarrote = 22, idProveedor_Carne = 22, idProveedor_FrutaVerdura = 22, idProveedor_Desechable = 22, idProveedor_Agua = 22, idProveedor_Platillo = 22, idProveedor_Tortilla = 22 },
new DatoRevisionExpress (){ folio ="171/0262", idProveedor_Abarrote = 22, idProveedor_Carne = 22, idProveedor_FrutaVerdura = 22, idProveedor_Desechable = 22, idProveedor_Agua = 22, idProveedor_Platillo = 22, idProveedor_Tortilla = 22 },
new DatoRevisionExpress (){ folio ="171/0263", idProveedor_Abarrote = 22, idProveedor_Carne = 22, idProveedor_FrutaVerdura = 22, idProveedor_Desechable = 22, idProveedor_Agua = 22, idProveedor_Platillo = 22, idProveedor_Tortilla = 22 },
new DatoRevisionExpress (){ folio ="171/0264", idProveedor_Abarrote = 22, idProveedor_Carne = 22, idProveedor_FrutaVerdura = 22, idProveedor_Desechable = 22, idProveedor_Agua = 22, idProveedor_Platillo = 22, idProveedor_Tortilla = 22 },
new DatoRevisionExpress (){ folio ="277/0347", idProveedor_Abarrote = 22, idProveedor_Carne = 22, idProveedor_FrutaVerdura = 22, idProveedor_Desechable = 22, idProveedor_Agua = 22, idProveedor_Platillo = 22, idProveedor_Tortilla = 22 },
new DatoRevisionExpress (){ folio ="277/0348", idProveedor_Abarrote = 22, idProveedor_Carne = 22, idProveedor_FrutaVerdura = 22, idProveedor_Desechable = 22, idProveedor_Agua = 22, idProveedor_Platillo = 22, idProveedor_Tortilla = 22 },
new DatoRevisionExpress (){ folio ="277/0349", idProveedor_Abarrote = 22, idProveedor_Carne = 22, idProveedor_FrutaVerdura = 22, idProveedor_Desechable = 22, idProveedor_Agua = 22, idProveedor_Platillo = 22, idProveedor_Tortilla = 22 },
new DatoRevisionExpress (){ folio ="277/0350", idProveedor_Abarrote = 22, idProveedor_Carne = 22, idProveedor_FrutaVerdura = 22, idProveedor_Desechable = 22, idProveedor_Agua = 22, idProveedor_Platillo = 22, idProveedor_Tortilla = 22 },
new DatoRevisionExpress (){ folio ="277/0351", idProveedor_Abarrote = 22, idProveedor_Carne = 22, idProveedor_FrutaVerdura = 22, idProveedor_Desechable = 22, idProveedor_Agua = 22, idProveedor_Platillo = 22, idProveedor_Tortilla = 22 },
new DatoRevisionExpress (){ folio ="286/0322", idProveedor_Abarrote = 22, idProveedor_Carne = 22, idProveedor_FrutaVerdura = 22, idProveedor_Desechable = 22, idProveedor_Agua = 22, idProveedor_Platillo = 22, idProveedor_Tortilla = 22 },
new DatoRevisionExpress (){ folio ="286/0323", idProveedor_Abarrote = 22, idProveedor_Carne = 22, idProveedor_FrutaVerdura = 22, idProveedor_Desechable = 22, idProveedor_Agua = 22, idProveedor_Platillo = 22, idProveedor_Tortilla = 22 },
new DatoRevisionExpress (){ folio ="286/0324", idProveedor_Abarrote = 22, idProveedor_Carne = 22, idProveedor_FrutaVerdura = 22, idProveedor_Desechable = 22, idProveedor_Agua = 22, idProveedor_Platillo = 22, idProveedor_Tortilla = 22 },
new DatoRevisionExpress (){ folio ="286/0325", idProveedor_Abarrote = 22, idProveedor_Carne = 22, idProveedor_FrutaVerdura = 22, idProveedor_Desechable = 22, idProveedor_Agua = 22, idProveedor_Platillo = 22, idProveedor_Tortilla = 22 },
new DatoRevisionExpress (){ folio ="287/0380", idProveedor_Abarrote = 22, idProveedor_Carne = 22, idProveedor_FrutaVerdura = 22, idProveedor_Desechable = 22, idProveedor_Agua = 22, idProveedor_Platillo = 22, idProveedor_Tortilla = 22 },
new DatoRevisionExpress (){ folio ="287/0381", idProveedor_Abarrote = 22, idProveedor_Carne = 22, idProveedor_FrutaVerdura = 22, idProveedor_Desechable = 22, idProveedor_Agua = 22, idProveedor_Platillo = 22, idProveedor_Tortilla = 22 },
new DatoRevisionExpress (){ folio ="287/0382", idProveedor_Abarrote = 22, idProveedor_Carne = 22, idProveedor_FrutaVerdura = 22, idProveedor_Desechable = 22, idProveedor_Agua = 22, idProveedor_Platillo = 22, idProveedor_Tortilla = 22 },
new DatoRevisionExpress (){ folio ="287/0383", idProveedor_Abarrote = 22, idProveedor_Carne = 22, idProveedor_FrutaVerdura = 22, idProveedor_Desechable = 22, idProveedor_Agua = 22, idProveedor_Platillo = 22, idProveedor_Tortilla = 22 },
new DatoRevisionExpress (){ folio ="288/0296", idProveedor_Abarrote = 22, idProveedor_Carne = 22, idProveedor_FrutaVerdura = 22, idProveedor_Desechable = 22, idProveedor_Agua = 22, idProveedor_Platillo = 22, idProveedor_Tortilla = 22 },
new DatoRevisionExpress (){ folio ="288/0297", idProveedor_Abarrote = 22, idProveedor_Carne = 22, idProveedor_FrutaVerdura = 22, idProveedor_Desechable = 22, idProveedor_Agua = 22, idProveedor_Platillo = 22, idProveedor_Tortilla = 22 },
new DatoRevisionExpress (){ folio ="288/0298", idProveedor_Abarrote = 22, idProveedor_Carne = 22, idProveedor_FrutaVerdura = 22, idProveedor_Desechable = 22, idProveedor_Agua = 22, idProveedor_Platillo = 22, idProveedor_Tortilla = 22 },
new DatoRevisionExpress (){ folio ="288/0299", idProveedor_Abarrote = 22, idProveedor_Carne = 22, idProveedor_FrutaVerdura = 22, idProveedor_Desechable = 22, idProveedor_Agua = 22, idProveedor_Platillo = 22, idProveedor_Tortilla = 22 },
new DatoRevisionExpress (){ folio ="288/0300", idProveedor_Abarrote = 22, idProveedor_Carne = 22, idProveedor_FrutaVerdura = 22, idProveedor_Desechable = 22, idProveedor_Agua = 22, idProveedor_Platillo = 22, idProveedor_Tortilla = 22 },
new DatoRevisionExpress (){ folio ="290/0200", idProveedor_Abarrote = 22, idProveedor_Carne = 22, idProveedor_FrutaVerdura = 22, idProveedor_Desechable = 22, idProveedor_Agua = 22, idProveedor_Platillo = 22, idProveedor_Tortilla = 22 },
new DatoRevisionExpress (){ folio ="290/0201", idProveedor_Abarrote = 22, idProveedor_Carne = 22, idProveedor_FrutaVerdura = 22, idProveedor_Desechable = 22, idProveedor_Agua = 22, idProveedor_Platillo = 22, idProveedor_Tortilla = 22 },
new DatoRevisionExpress (){ folio ="290/0202", idProveedor_Abarrote = 22, idProveedor_Carne = 22, idProveedor_FrutaVerdura = 22, idProveedor_Desechable = 22, idProveedor_Agua = 22, idProveedor_Platillo = 22, idProveedor_Tortilla = 22 },
new DatoRevisionExpress (){ folio ="290/0203", idProveedor_Abarrote = 22, idProveedor_Carne = 22, idProveedor_FrutaVerdura = 22, idProveedor_Desechable = 22, idProveedor_Agua = 22, idProveedor_Platillo = 22, idProveedor_Tortilla = 22 },
new DatoRevisionExpress (){ folio ="298/0342", idProveedor_Abarrote = 22, idProveedor_Carne = 22, idProveedor_FrutaVerdura = 22, idProveedor_Desechable = 22, idProveedor_Agua = 22, idProveedor_Platillo = 22, idProveedor_Tortilla = 22 },
new DatoRevisionExpress (){ folio ="298/0343", idProveedor_Abarrote = 22, idProveedor_Carne = 22, idProveedor_FrutaVerdura = 22, idProveedor_Desechable = 22, idProveedor_Agua = 22, idProveedor_Platillo = 22, idProveedor_Tortilla = 22 },
new DatoRevisionExpress (){ folio ="306/0316", idProveedor_Abarrote = 22, idProveedor_Carne = 22, idProveedor_FrutaVerdura = 22, idProveedor_Desechable = 22, idProveedor_Agua = 22, idProveedor_Platillo = 22, idProveedor_Tortilla = 22 },
new DatoRevisionExpress (){ folio ="306/0317", idProveedor_Abarrote = 22, idProveedor_Carne = 22, idProveedor_FrutaVerdura = 22, idProveedor_Desechable = 22, idProveedor_Agua = 22, idProveedor_Platillo = 22, idProveedor_Tortilla = 22 },
new DatoRevisionExpress (){ folio ="306/0318", idProveedor_Abarrote = 22, idProveedor_Carne = 22, idProveedor_FrutaVerdura = 22, idProveedor_Desechable = 22, idProveedor_Agua = 22, idProveedor_Platillo = 22, idProveedor_Tortilla = 22 },
new DatoRevisionExpress (){ folio ="313/0323", idProveedor_Abarrote = 22, idProveedor_Carne = 22, idProveedor_FrutaVerdura = 22, idProveedor_Desechable = 22, idProveedor_Agua = 22, idProveedor_Platillo = 22, idProveedor_Tortilla = 22 },
new DatoRevisionExpress (){ folio ="313/0324", idProveedor_Abarrote = 22, idProveedor_Carne = 22, idProveedor_FrutaVerdura = 22, idProveedor_Desechable = 22, idProveedor_Agua = 22, idProveedor_Platillo = 22, idProveedor_Tortilla = 22 },
new DatoRevisionExpress (){ folio ="313/0325", idProveedor_Abarrote = 22, idProveedor_Carne = 22, idProveedor_FrutaVerdura = 22, idProveedor_Desechable = 22, idProveedor_Agua = 22, idProveedor_Platillo = 22, idProveedor_Tortilla = 22 },
new DatoRevisionExpress (){ folio ="317/0292", idProveedor_Abarrote = 22, idProveedor_Carne = 22, idProveedor_FrutaVerdura = 22, idProveedor_Desechable = 22, idProveedor_Agua = 22, idProveedor_Platillo = 22, idProveedor_Tortilla = 22 },
new DatoRevisionExpress (){ folio ="317/0293", idProveedor_Abarrote = 22, idProveedor_Carne = 22, idProveedor_FrutaVerdura = 22, idProveedor_Desechable = 22, idProveedor_Agua = 22, idProveedor_Platillo = 22, idProveedor_Tortilla = 22 },
new DatoRevisionExpress (){ folio ="317/0294", idProveedor_Abarrote = 22, idProveedor_Carne = 22, idProveedor_FrutaVerdura = 22, idProveedor_Desechable = 22, idProveedor_Agua = 22, idProveedor_Platillo = 22, idProveedor_Tortilla = 22 },
new DatoRevisionExpress (){ folio ="317/0295", idProveedor_Abarrote = 22, idProveedor_Carne = 22, idProveedor_FrutaVerdura = 22, idProveedor_Desechable = 22, idProveedor_Agua = 22, idProveedor_Platillo = 22, idProveedor_Tortilla = 22 },
new DatoRevisionExpress (){ folio ="317/0296", idProveedor_Abarrote = 22, idProveedor_Carne = 22, idProveedor_FrutaVerdura = 22, idProveedor_Desechable = 22, idProveedor_Agua = 22, idProveedor_Platillo = 22, idProveedor_Tortilla = 22 },
new DatoRevisionExpress (){ folio ="319/0141", idProveedor_Abarrote = 22, idProveedor_Carne = 22, idProveedor_FrutaVerdura = 22, idProveedor_Desechable = 22, idProveedor_Agua = 22, idProveedor_Platillo = 22, idProveedor_Tortilla = 22 },
new DatoRevisionExpress (){ folio ="319/0142", idProveedor_Abarrote = 22, idProveedor_Carne = 22, idProveedor_FrutaVerdura = 22, idProveedor_Desechable = 22, idProveedor_Agua = 22, idProveedor_Platillo = 22, idProveedor_Tortilla = 22 },
new DatoRevisionExpress (){ folio ="319/0143", idProveedor_Abarrote = 22, idProveedor_Carne = 22, idProveedor_FrutaVerdura = 22, idProveedor_Desechable = 22, idProveedor_Agua = 22, idProveedor_Platillo = 22, idProveedor_Tortilla = 22 },
new DatoRevisionExpress (){ folio ="320/0264", idProveedor_Abarrote = 22, idProveedor_Carne = 22, idProveedor_FrutaVerdura = 22, idProveedor_Desechable = 22, idProveedor_Agua = 22, idProveedor_Platillo = 22, idProveedor_Tortilla = 22 },
new DatoRevisionExpress (){ folio ="320/0265", idProveedor_Abarrote = 22, idProveedor_Carne = 22, idProveedor_FrutaVerdura = 22, idProveedor_Desechable = 22, idProveedor_Agua = 22, idProveedor_Platillo = 22, idProveedor_Tortilla = 22 },
new DatoRevisionExpress (){ folio ="324/0182", idProveedor_Abarrote = 22, idProveedor_Carne = 22, idProveedor_FrutaVerdura = 22, idProveedor_Desechable = 22, idProveedor_Agua = 22, idProveedor_Platillo = 22, idProveedor_Tortilla = 22 },
new DatoRevisionExpress (){ folio ="324/0183", idProveedor_Abarrote = 22, idProveedor_Carne = 22, idProveedor_FrutaVerdura = 22, idProveedor_Desechable = 22, idProveedor_Agua = 22, idProveedor_Platillo = 22, idProveedor_Tortilla = 22 },
new DatoRevisionExpress (){ folio ="324/0184", idProveedor_Abarrote = 22, idProveedor_Carne = 22, idProveedor_FrutaVerdura = 22, idProveedor_Desechable = 22, idProveedor_Agua = 22, idProveedor_Platillo = 22, idProveedor_Tortilla = 22 },
new DatoRevisionExpress (){ folio ="324/0185", idProveedor_Abarrote = 22, idProveedor_Carne = 22, idProveedor_FrutaVerdura = 22, idProveedor_Desechable = 22, idProveedor_Agua = 22, idProveedor_Platillo = 22, idProveedor_Tortilla = 22 },
new DatoRevisionExpress (){ folio ="334/0185", idProveedor_Abarrote = 22, idProveedor_Carne = 22, idProveedor_FrutaVerdura = 22, idProveedor_Desechable = 22, idProveedor_Agua = 22, idProveedor_Platillo = 22, idProveedor_Tortilla = 22 },
new DatoRevisionExpress (){ folio ="334/0186", idProveedor_Abarrote = 22, idProveedor_Carne = 22, idProveedor_FrutaVerdura = 22, idProveedor_Desechable = 22, idProveedor_Agua = 22, idProveedor_Platillo = 22, idProveedor_Tortilla = 22 },
new DatoRevisionExpress (){ folio ="334/0187", idProveedor_Abarrote = 22, idProveedor_Carne = 22, idProveedor_FrutaVerdura = 22, idProveedor_Desechable = 22, idProveedor_Agua = 22, idProveedor_Platillo = 22, idProveedor_Tortilla = 22 },
new DatoRevisionExpress (){ folio ="334/0188", idProveedor_Abarrote = 22, idProveedor_Carne = 22, idProveedor_FrutaVerdura = 22, idProveedor_Desechable = 22, idProveedor_Agua = 22, idProveedor_Platillo = 22, idProveedor_Tortilla = 22 },
new DatoRevisionExpress (){ folio ="375/0201", idProveedor_Abarrote = 22, idProveedor_Carne = 22, idProveedor_FrutaVerdura = 22, idProveedor_Desechable = 22, idProveedor_Agua = 22, idProveedor_Platillo = 22, idProveedor_Tortilla = 22 },
new DatoRevisionExpress (){ folio ="375/0202", idProveedor_Abarrote = 22, idProveedor_Carne = 22, idProveedor_FrutaVerdura = 22, idProveedor_Desechable = 22, idProveedor_Agua = 22, idProveedor_Platillo = 22, idProveedor_Tortilla = 22 },
new DatoRevisionExpress (){ folio ="375/0203", idProveedor_Abarrote = 22, idProveedor_Carne = 22, idProveedor_FrutaVerdura = 22, idProveedor_Desechable = 22, idProveedor_Agua = 22, idProveedor_Platillo = 22, idProveedor_Tortilla = 22 },
new DatoRevisionExpress (){ folio ="375/0204", idProveedor_Abarrote = 22, idProveedor_Carne = 22, idProveedor_FrutaVerdura = 22, idProveedor_Desechable = 22, idProveedor_Agua = 22, idProveedor_Platillo = 22, idProveedor_Tortilla = 22 },
new DatoRevisionExpress (){ folio ="422/0184", idProveedor_Abarrote = 22, idProveedor_Carne = 22, idProveedor_FrutaVerdura = 22, idProveedor_Desechable = 22, idProveedor_Agua = 22, idProveedor_Platillo = 22, idProveedor_Tortilla = 22 },
new DatoRevisionExpress (){ folio ="422/0186", idProveedor_Abarrote = 22, idProveedor_Carne = 22, idProveedor_FrutaVerdura = 22, idProveedor_Desechable = 22, idProveedor_Agua = 22, idProveedor_Platillo = 22, idProveedor_Tortilla = 22 },
new DatoRevisionExpress (){ folio ="422/0187", idProveedor_Abarrote = 22, idProveedor_Carne = 22, idProveedor_FrutaVerdura = 22, idProveedor_Desechable = 22, idProveedor_Agua = 22, idProveedor_Platillo = 22, idProveedor_Tortilla = 22 },
new DatoRevisionExpress (){ folio ="422/0188", idProveedor_Abarrote = 22, idProveedor_Carne = 22, idProveedor_FrutaVerdura = 22, idProveedor_Desechable = 22, idProveedor_Agua = 22, idProveedor_Platillo = 22, idProveedor_Tortilla = 22 },
new DatoRevisionExpress (){ folio ="422/0189", idProveedor_Abarrote = 22, idProveedor_Carne = 22, idProveedor_FrutaVerdura = 22, idProveedor_Desechable = 22, idProveedor_Agua = 22, idProveedor_Platillo = 22, idProveedor_Tortilla = 22 },
new DatoRevisionExpress (){ folio ="422/0190", idProveedor_Abarrote = 22, idProveedor_Carne = 22, idProveedor_FrutaVerdura = 22, idProveedor_Desechable = 22, idProveedor_Agua = 22, idProveedor_Platillo = 22, idProveedor_Tortilla = 22 },
new DatoRevisionExpress (){ folio ="426/0169", idProveedor_Abarrote = 22, idProveedor_Carne = 22, idProveedor_FrutaVerdura = 22, idProveedor_Desechable = 22, idProveedor_Agua = 22, idProveedor_Platillo = 22, idProveedor_Tortilla = 22 },
new DatoRevisionExpress (){ folio ="426/0170", idProveedor_Abarrote = 22, idProveedor_Carne = 22, idProveedor_FrutaVerdura = 22, idProveedor_Desechable = 22, idProveedor_Agua = 22, idProveedor_Platillo = 22, idProveedor_Tortilla = 22 },
new DatoRevisionExpress (){ folio ="426/0171", idProveedor_Abarrote = 22, idProveedor_Carne = 22, idProveedor_FrutaVerdura = 22, idProveedor_Desechable = 22, idProveedor_Agua = 22, idProveedor_Platillo = 22, idProveedor_Tortilla = 22 },
new DatoRevisionExpress (){ folio ="426/0172", idProveedor_Abarrote = 22, idProveedor_Carne = 22, idProveedor_FrutaVerdura = 22, idProveedor_Desechable = 22, idProveedor_Agua = 22, idProveedor_Platillo = 22, idProveedor_Tortilla = 22 },
new DatoRevisionExpress (){ folio ="428/0167", idProveedor_Abarrote = 22, idProveedor_Carne = 22, idProveedor_FrutaVerdura = 22, idProveedor_Desechable = 22, idProveedor_Agua = 22, idProveedor_Platillo = 22, idProveedor_Tortilla = 22 },
new DatoRevisionExpress (){ folio ="428/0169", idProveedor_Abarrote = 22, idProveedor_Carne = 22, idProveedor_FrutaVerdura = 22, idProveedor_Desechable = 22, idProveedor_Agua = 22, idProveedor_Platillo = 22, idProveedor_Tortilla = 22 },
new DatoRevisionExpress (){ folio ="428/0170", idProveedor_Abarrote = 22, idProveedor_Carne = 22, idProveedor_FrutaVerdura = 22, idProveedor_Desechable = 22, idProveedor_Agua = 22, idProveedor_Platillo = 22, idProveedor_Tortilla = 22 },
new DatoRevisionExpress (){ folio ="428/0171", idProveedor_Abarrote = 22, idProveedor_Carne = 22, idProveedor_FrutaVerdura = 22, idProveedor_Desechable = 22, idProveedor_Agua = 22, idProveedor_Platillo = 22, idProveedor_Tortilla = 22 },
new DatoRevisionExpress (){ folio ="428/0172", idProveedor_Abarrote = 22, idProveedor_Carne = 22, idProveedor_FrutaVerdura = 22, idProveedor_Desechable = 22, idProveedor_Agua = 22, idProveedor_Platillo = 22, idProveedor_Tortilla = 22 },
new DatoRevisionExpress (){ folio ="428/0173", idProveedor_Abarrote = 22, idProveedor_Carne = 22, idProveedor_FrutaVerdura = 22, idProveedor_Desechable = 22, idProveedor_Agua = 22, idProveedor_Platillo = 22, idProveedor_Tortilla = 22 },
new DatoRevisionExpress (){ folio ="428/0174", idProveedor_Abarrote = 22, idProveedor_Carne = 22, idProveedor_FrutaVerdura = 22, idProveedor_Desechable = 22, idProveedor_Agua = 22, idProveedor_Platillo = 22, idProveedor_Tortilla = 22 },
new DatoRevisionExpress (){ folio ="429/0170", idProveedor_Abarrote = 22, idProveedor_Carne = 22, idProveedor_FrutaVerdura = 22, idProveedor_Desechable = 22, idProveedor_Agua = 22, idProveedor_Platillo = 22, idProveedor_Tortilla = 22 },
new DatoRevisionExpress (){ folio ="429/0171", idProveedor_Abarrote = 22, idProveedor_Carne = 22, idProveedor_FrutaVerdura = 22, idProveedor_Desechable = 22, idProveedor_Agua = 22, idProveedor_Platillo = 22, idProveedor_Tortilla = 22 },
new DatoRevisionExpress (){ folio ="429/0172", idProveedor_Abarrote = 22, idProveedor_Carne = 22, idProveedor_FrutaVerdura = 22, idProveedor_Desechable = 22, idProveedor_Agua = 22, idProveedor_Platillo = 22, idProveedor_Tortilla = 22 },
new DatoRevisionExpress (){ folio ="449/0114", idProveedor_Abarrote = 22, idProveedor_Carne = 22, idProveedor_FrutaVerdura = 22, idProveedor_Desechable = 22, idProveedor_Agua = 22, idProveedor_Platillo = 22, idProveedor_Tortilla = 22 },
new DatoRevisionExpress (){ folio ="449/0115", idProveedor_Abarrote = 22, idProveedor_Carne = 22, idProveedor_FrutaVerdura = 22, idProveedor_Desechable = 22, idProveedor_Agua = 22, idProveedor_Platillo = 22, idProveedor_Tortilla = 22 },
new DatoRevisionExpress (){ folio ="449/0116", idProveedor_Abarrote = 22, idProveedor_Carne = 22, idProveedor_FrutaVerdura = 22, idProveedor_Desechable = 22, idProveedor_Agua = 22, idProveedor_Platillo = 22, idProveedor_Tortilla = 22 },
new DatoRevisionExpress (){ folio ="449/0117", idProveedor_Abarrote = 22, idProveedor_Carne = 22, idProveedor_FrutaVerdura = 22, idProveedor_Desechable = 22, idProveedor_Agua = 22, idProveedor_Platillo = 22, idProveedor_Tortilla = 22 },
new DatoRevisionExpress (){ folio ="449/0118", idProveedor_Abarrote = 22, idProveedor_Carne = 22, idProveedor_FrutaVerdura = 22, idProveedor_Desechable = 22, idProveedor_Agua = 22, idProveedor_Platillo = 22, idProveedor_Tortilla = 22 },
new DatoRevisionExpress (){ folio ="449/0119", idProveedor_Abarrote = 22, idProveedor_Carne = 22, idProveedor_FrutaVerdura = 22, idProveedor_Desechable = 22, idProveedor_Agua = 22, idProveedor_Platillo = 22, idProveedor_Tortilla = 22 },
new DatoRevisionExpress (){ folio ="449/0120", idProveedor_Abarrote = 22, idProveedor_Carne = 22, idProveedor_FrutaVerdura = 22, idProveedor_Desechable = 22, idProveedor_Agua = 22, idProveedor_Platillo = 22, idProveedor_Tortilla = 22 },
new DatoRevisionExpress (){ folio ="449/0121", idProveedor_Abarrote = 22, idProveedor_Carne = 22, idProveedor_FrutaVerdura = 22, idProveedor_Desechable = 22, idProveedor_Agua = 22, idProveedor_Platillo = 22, idProveedor_Tortilla = 22 },
new DatoRevisionExpress (){ folio ="451/0106", idProveedor_Abarrote = 22, idProveedor_Carne = 22, idProveedor_FrutaVerdura = 22, idProveedor_Desechable = 22, idProveedor_Agua = 22, idProveedor_Platillo = 22, idProveedor_Tortilla = 22 },
new DatoRevisionExpress (){ folio ="451/0107", idProveedor_Abarrote = 22, idProveedor_Carne = 22, idProveedor_FrutaVerdura = 22, idProveedor_Desechable = 22, idProveedor_Agua = 22, idProveedor_Platillo = 22, idProveedor_Tortilla = 22 },
new DatoRevisionExpress (){ folio ="451/0108", idProveedor_Abarrote = 22, idProveedor_Carne = 22, idProveedor_FrutaVerdura = 22, idProveedor_Desechable = 22, idProveedor_Agua = 22, idProveedor_Platillo = 22, idProveedor_Tortilla = 22 },
new DatoRevisionExpress (){ folio ="451/0109", idProveedor_Abarrote = 22, idProveedor_Carne = 22, idProveedor_FrutaVerdura = 22, idProveedor_Desechable = 22, idProveedor_Agua = 22, idProveedor_Platillo = 22, idProveedor_Tortilla = 22 },
new DatoRevisionExpress (){ folio ="451/0110", idProveedor_Abarrote = 22, idProveedor_Carne = 22, idProveedor_FrutaVerdura = 22, idProveedor_Desechable = 22, idProveedor_Agua = 22, idProveedor_Platillo = 22, idProveedor_Tortilla = 22 },
new DatoRevisionExpress (){ folio ="451/0111", idProveedor_Abarrote = 22, idProveedor_Carne = 22, idProveedor_FrutaVerdura = 22, idProveedor_Desechable = 22, idProveedor_Agua = 22, idProveedor_Platillo = 22, idProveedor_Tortilla = 22 },
new DatoRevisionExpress (){ folio ="451/0112", idProveedor_Abarrote = 22, idProveedor_Carne = 22, idProveedor_FrutaVerdura = 22, idProveedor_Desechable = 22, idProveedor_Agua = 22, idProveedor_Platillo = 22, idProveedor_Tortilla = 22 },
new DatoRevisionExpress (){ folio ="451/0113", idProveedor_Abarrote = 22, idProveedor_Carne = 22, idProveedor_FrutaVerdura = 22, idProveedor_Desechable = 22, idProveedor_Agua = 22, idProveedor_Platillo = 22, idProveedor_Tortilla = 22 },
new DatoRevisionExpress (){ folio ="452/0105", idProveedor_Abarrote = 22, idProveedor_Carne = 22, idProveedor_FrutaVerdura = 22, idProveedor_Desechable = 22, idProveedor_Agua = 22, idProveedor_Platillo = 22, idProveedor_Tortilla = 22 },
new DatoRevisionExpress (){ folio ="452/0106", idProveedor_Abarrote = 22, idProveedor_Carne = 22, idProveedor_FrutaVerdura = 22, idProveedor_Desechable = 22, idProveedor_Agua = 22, idProveedor_Platillo = 22, idProveedor_Tortilla = 22 },
new DatoRevisionExpress (){ folio ="452/0107", idProveedor_Abarrote = 22, idProveedor_Carne = 22, idProveedor_FrutaVerdura = 22, idProveedor_Desechable = 22, idProveedor_Agua = 22, idProveedor_Platillo = 22, idProveedor_Tortilla = 22 },
new DatoRevisionExpress (){ folio ="453/0107", idProveedor_Abarrote = 22, idProveedor_Carne = 22, idProveedor_FrutaVerdura = 22, idProveedor_Desechable = 22, idProveedor_Agua = 22, idProveedor_Platillo = 22, idProveedor_Tortilla = 22 },
new DatoRevisionExpress (){ folio ="453/0108", idProveedor_Abarrote = 22, idProveedor_Carne = 22, idProveedor_FrutaVerdura = 22, idProveedor_Desechable = 22, idProveedor_Agua = 22, idProveedor_Platillo = 22, idProveedor_Tortilla = 22 },
new DatoRevisionExpress (){ folio ="453/0109", idProveedor_Abarrote = 22, idProveedor_Carne = 22, idProveedor_FrutaVerdura = 22, idProveedor_Desechable = 22, idProveedor_Agua = 22, idProveedor_Platillo = 22, idProveedor_Tortilla = 22 },
new DatoRevisionExpress (){ folio ="453/0110", idProveedor_Abarrote = 22, idProveedor_Carne = 22, idProveedor_FrutaVerdura = 22, idProveedor_Desechable = 22, idProveedor_Agua = 22, idProveedor_Platillo = 22, idProveedor_Tortilla = 22 },
new DatoRevisionExpress (){ folio ="454/0099", idProveedor_Abarrote = 22, idProveedor_Carne = 22, idProveedor_FrutaVerdura = 22, idProveedor_Desechable = 22, idProveedor_Agua = 22, idProveedor_Platillo = 22, idProveedor_Tortilla = 22 },
new DatoRevisionExpress (){ folio ="454/0100", idProveedor_Abarrote = 22, idProveedor_Carne = 22, idProveedor_FrutaVerdura = 22, idProveedor_Desechable = 22, idProveedor_Agua = 22, idProveedor_Platillo = 22, idProveedor_Tortilla = 22 },
new DatoRevisionExpress (){ folio ="459/0085", idProveedor_Abarrote = 22, idProveedor_Carne = 22, idProveedor_FrutaVerdura = 22, idProveedor_Desechable = 22, idProveedor_Agua = 22, idProveedor_Platillo = 22, idProveedor_Tortilla = 22 },
new DatoRevisionExpress (){ folio ="459/0086", idProveedor_Abarrote = 22, idProveedor_Carne = 22, idProveedor_FrutaVerdura = 22, idProveedor_Desechable = 22, idProveedor_Agua = 22, idProveedor_Platillo = 22, idProveedor_Tortilla = 22 },
new DatoRevisionExpress (){ folio ="459/0087", idProveedor_Abarrote = 22, idProveedor_Carne = 22, idProveedor_FrutaVerdura = 22, idProveedor_Desechable = 22, idProveedor_Agua = 22, idProveedor_Platillo = 22, idProveedor_Tortilla = 22 },
new DatoRevisionExpress (){ folio ="459/0088", idProveedor_Abarrote = 22, idProveedor_Carne = 22, idProveedor_FrutaVerdura = 22, idProveedor_Desechable = 22, idProveedor_Agua = 22, idProveedor_Platillo = 22, idProveedor_Tortilla = 22 },
new DatoRevisionExpress (){ folio ="459/0089", idProveedor_Abarrote = 22, idProveedor_Carne = 22, idProveedor_FrutaVerdura = 22, idProveedor_Desechable = 22, idProveedor_Agua = 22, idProveedor_Platillo = 22, idProveedor_Tortilla = 22 },
new DatoRevisionExpress (){ folio ="459/0090", idProveedor_Abarrote = 22, idProveedor_Carne = 22, idProveedor_FrutaVerdura = 22, idProveedor_Desechable = 22, idProveedor_Agua = 22, idProveedor_Platillo = 22, idProveedor_Tortilla = 22 },
new DatoRevisionExpress (){ folio ="459/0091", idProveedor_Abarrote = 22, idProveedor_Carne = 22, idProveedor_FrutaVerdura = 22, idProveedor_Desechable = 22, idProveedor_Agua = 22, idProveedor_Platillo = 22, idProveedor_Tortilla = 22 },
new DatoRevisionExpress (){ folio ="459/0092", idProveedor_Abarrote = 22, idProveedor_Carne = 22, idProveedor_FrutaVerdura = 22, idProveedor_Desechable = 22, idProveedor_Agua = 22, idProveedor_Platillo = 22, idProveedor_Tortilla = 22 },
new DatoRevisionExpress (){ folio ="462/0078", idProveedor_Abarrote = 22, idProveedor_Carne = 22, idProveedor_FrutaVerdura = 22, idProveedor_Desechable = 22, idProveedor_Agua = 22, idProveedor_Platillo = 22, idProveedor_Tortilla = 22 },
new DatoRevisionExpress (){ folio ="462/0079", idProveedor_Abarrote = 22, idProveedor_Carne = 22, idProveedor_FrutaVerdura = 22, idProveedor_Desechable = 22, idProveedor_Agua = 22, idProveedor_Platillo = 22, idProveedor_Tortilla = 22 },
new DatoRevisionExpress (){ folio ="462/0080", idProveedor_Abarrote = 22, idProveedor_Carne = 22, idProveedor_FrutaVerdura = 22, idProveedor_Desechable = 22, idProveedor_Agua = 22, idProveedor_Platillo = 22, idProveedor_Tortilla = 22 },
new DatoRevisionExpress (){ folio ="462/0081", idProveedor_Abarrote = 22, idProveedor_Carne = 22, idProveedor_FrutaVerdura = 22, idProveedor_Desechable = 22, idProveedor_Agua = 22, idProveedor_Platillo = 22, idProveedor_Tortilla = 22 },
new DatoRevisionExpress (){ folio ="462/0082", idProveedor_Abarrote = 22, idProveedor_Carne = 22, idProveedor_FrutaVerdura = 22, idProveedor_Desechable = 22, idProveedor_Agua = 22, idProveedor_Platillo = 22, idProveedor_Tortilla = 22 },
new DatoRevisionExpress (){ folio ="462/0083", idProveedor_Abarrote = 22, idProveedor_Carne = 22, idProveedor_FrutaVerdura = 22, idProveedor_Desechable = 22, idProveedor_Agua = 22, idProveedor_Platillo = 22, idProveedor_Tortilla = 22 },
new DatoRevisionExpress (){ folio ="462/0084", idProveedor_Abarrote = 22, idProveedor_Carne = 22, idProveedor_FrutaVerdura = 22, idProveedor_Desechable = 22, idProveedor_Agua = 22, idProveedor_Platillo = 22, idProveedor_Tortilla = 22 },
new DatoRevisionExpress (){ folio ="026/0398", idProveedor_Abarrote = 22, idProveedor_Carne = 22, idProveedor_FrutaVerdura = 22, idProveedor_Desechable = 22, idProveedor_Agua = 22, idProveedor_Platillo = 22, idProveedor_Tortilla = 22 },
new DatoRevisionExpress (){ folio ="026/0399", idProveedor_Abarrote = 22, idProveedor_Carne = 22, idProveedor_FrutaVerdura = 22, idProveedor_Desechable = 22, idProveedor_Agua = 22, idProveedor_Platillo = 22, idProveedor_Tortilla = 22 },
new DatoRevisionExpress (){ folio ="026/0400", idProveedor_Abarrote = 22, idProveedor_Carne = 22, idProveedor_FrutaVerdura = 22, idProveedor_Desechable = 22, idProveedor_Agua = 22, idProveedor_Platillo = 22, idProveedor_Tortilla = 22 },
new DatoRevisionExpress (){ folio ="026/0401", idProveedor_Abarrote = 22, idProveedor_Carne = 22, idProveedor_FrutaVerdura = 22, idProveedor_Desechable = 22, idProveedor_Agua = 22, idProveedor_Platillo = 22, idProveedor_Tortilla = 22 },
new DatoRevisionExpress (){ folio ="026/0402", idProveedor_Abarrote = 22, idProveedor_Carne = 22, idProveedor_FrutaVerdura = 22, idProveedor_Desechable = 22, idProveedor_Agua = 22, idProveedor_Platillo = 22, idProveedor_Tortilla = 22 },
new DatoRevisionExpress (){ folio ="026/0403", idProveedor_Abarrote = 22, idProveedor_Carne = 22, idProveedor_FrutaVerdura = 22, idProveedor_Desechable = 22, idProveedor_Agua = 22, idProveedor_Platillo = 22, idProveedor_Tortilla = 22 },
new DatoRevisionExpress (){ folio ="035/0406", idProveedor_Abarrote = 22, idProveedor_Carne = 22, idProveedor_FrutaVerdura = 22, idProveedor_Desechable = 22, idProveedor_Agua = 22, idProveedor_Platillo = 22, idProveedor_Tortilla = 22 },
new DatoRevisionExpress (){ folio ="035/0407", idProveedor_Abarrote = 22, idProveedor_Carne = 22, idProveedor_FrutaVerdura = 22, idProveedor_Desechable = 22, idProveedor_Agua = 22, idProveedor_Platillo = 22, idProveedor_Tortilla = 22 },
new DatoRevisionExpress (){ folio ="035/0408", idProveedor_Abarrote = 22, idProveedor_Carne = 22, idProveedor_FrutaVerdura = 22, idProveedor_Desechable = 22, idProveedor_Agua = 22, idProveedor_Platillo = 22, idProveedor_Tortilla = 22 },
new DatoRevisionExpress (){ folio ="035/0409", idProveedor_Abarrote = 22, idProveedor_Carne = 22, idProveedor_FrutaVerdura = 22, idProveedor_Desechable = 22, idProveedor_Agua = 22, idProveedor_Platillo = 22, idProveedor_Tortilla = 22 },
new DatoRevisionExpress (){ folio ="036/0398", idProveedor_Abarrote = 22, idProveedor_Carne = 22, idProveedor_FrutaVerdura = 22, idProveedor_Desechable = 22, idProveedor_Agua = 22, idProveedor_Platillo = 22, idProveedor_Tortilla = 22 },
new DatoRevisionExpress (){ folio ="036/0399", idProveedor_Abarrote = 22, idProveedor_Carne = 22, idProveedor_FrutaVerdura = 22, idProveedor_Desechable = 22, idProveedor_Agua = 22, idProveedor_Platillo = 22, idProveedor_Tortilla = 22 },
new DatoRevisionExpress (){ folio ="036/0400", idProveedor_Abarrote = 22, idProveedor_Carne = 22, idProveedor_FrutaVerdura = 22, idProveedor_Desechable = 22, idProveedor_Agua = 22, idProveedor_Platillo = 22, idProveedor_Tortilla = 22 },
new DatoRevisionExpress (){ folio ="036/0401", idProveedor_Abarrote = 22, idProveedor_Carne = 22, idProveedor_FrutaVerdura = 22, idProveedor_Desechable = 22, idProveedor_Agua = 22, idProveedor_Platillo = 22, idProveedor_Tortilla = 22 },
new DatoRevisionExpress (){ folio ="090/0413", idProveedor_Abarrote = 22, idProveedor_Carne = 22, idProveedor_FrutaVerdura = 22, idProveedor_Desechable = 22, idProveedor_Agua = 22, idProveedor_Platillo = 22, idProveedor_Tortilla = 22 },
new DatoRevisionExpress (){ folio ="090/0414", idProveedor_Abarrote = 22, idProveedor_Carne = 22, idProveedor_FrutaVerdura = 22, idProveedor_Desechable = 22, idProveedor_Agua = 22, idProveedor_Platillo = 22, idProveedor_Tortilla = 22 },
new DatoRevisionExpress (){ folio ="090/0415", idProveedor_Abarrote = 22, idProveedor_Carne = 22, idProveedor_FrutaVerdura = 22, idProveedor_Desechable = 22, idProveedor_Agua = 22, idProveedor_Platillo = 22, idProveedor_Tortilla = 22 },
new DatoRevisionExpress (){ folio ="090/0416", idProveedor_Abarrote = 22, idProveedor_Carne = 22, idProveedor_FrutaVerdura = 22, idProveedor_Desechable = 22, idProveedor_Agua = 22, idProveedor_Platillo = 22, idProveedor_Tortilla = 22 },
new DatoRevisionExpress (){ folio ="090/0417", idProveedor_Abarrote = 22, idProveedor_Carne = 22, idProveedor_FrutaVerdura = 22, idProveedor_Desechable = 22, idProveedor_Agua = 22, idProveedor_Platillo = 22, idProveedor_Tortilla = 22 },
new DatoRevisionExpress (){ folio ="090/0418", idProveedor_Abarrote = 22, idProveedor_Carne = 22, idProveedor_FrutaVerdura = 22, idProveedor_Desechable = 22, idProveedor_Agua = 22, idProveedor_Platillo = 22, idProveedor_Tortilla = 22 },
new DatoRevisionExpress (){ folio ="101/0236", idProveedor_Abarrote = 22, idProveedor_Carne = 22, idProveedor_FrutaVerdura = 22, idProveedor_Desechable = 22, idProveedor_Agua = 22, idProveedor_Platillo = 22, idProveedor_Tortilla = 22 },
new DatoRevisionExpress (){ folio ="101/0237", idProveedor_Abarrote = 22, idProveedor_Carne = 22, idProveedor_FrutaVerdura = 22, idProveedor_Desechable = 22, idProveedor_Agua = 22, idProveedor_Platillo = 22, idProveedor_Tortilla = 22 },
new DatoRevisionExpress (){ folio ="171/0265", idProveedor_Abarrote = 22, idProveedor_Carne = 22, idProveedor_FrutaVerdura = 22, idProveedor_Desechable = 22, idProveedor_Agua = 22, idProveedor_Platillo = 22, idProveedor_Tortilla = 22 },
new DatoRevisionExpress (){ folio ="171/0266", idProveedor_Abarrote = 22, idProveedor_Carne = 22, idProveedor_FrutaVerdura = 22, idProveedor_Desechable = 22, idProveedor_Agua = 22, idProveedor_Platillo = 22, idProveedor_Tortilla = 22 },
new DatoRevisionExpress (){ folio ="171/0267", idProveedor_Abarrote = 22, idProveedor_Carne = 22, idProveedor_FrutaVerdura = 22, idProveedor_Desechable = 22, idProveedor_Agua = 22, idProveedor_Platillo = 22, idProveedor_Tortilla = 22 },
new DatoRevisionExpress (){ folio ="277/0352", idProveedor_Abarrote = 22, idProveedor_Carne = 22, idProveedor_FrutaVerdura = 22, idProveedor_Desechable = 22, idProveedor_Agua = 22, idProveedor_Platillo = 22, idProveedor_Tortilla = 22 },
new DatoRevisionExpress (){ folio ="277/0353", idProveedor_Abarrote = 22, idProveedor_Carne = 22, idProveedor_FrutaVerdura = 22, idProveedor_Desechable = 22, idProveedor_Agua = 22, idProveedor_Platillo = 22, idProveedor_Tortilla = 22 },
new DatoRevisionExpress (){ folio ="277/0354", idProveedor_Abarrote = 22, idProveedor_Carne = 22, idProveedor_FrutaVerdura = 22, idProveedor_Desechable = 22, idProveedor_Agua = 22, idProveedor_Platillo = 22, idProveedor_Tortilla = 22 },
new DatoRevisionExpress (){ folio ="277/0355", idProveedor_Abarrote = 22, idProveedor_Carne = 22, idProveedor_FrutaVerdura = 22, idProveedor_Desechable = 22, idProveedor_Agua = 22, idProveedor_Platillo = 22, idProveedor_Tortilla = 22 },
new DatoRevisionExpress (){ folio ="277/0356", idProveedor_Abarrote = 22, idProveedor_Carne = 22, idProveedor_FrutaVerdura = 22, idProveedor_Desechable = 22, idProveedor_Agua = 22, idProveedor_Platillo = 22, idProveedor_Tortilla = 22 },
new DatoRevisionExpress (){ folio ="286/0326", idProveedor_Abarrote = 22, idProveedor_Carne = 22, idProveedor_FrutaVerdura = 22, idProveedor_Desechable = 22, idProveedor_Agua = 22, idProveedor_Platillo = 22, idProveedor_Tortilla = 22 },
new DatoRevisionExpress (){ folio ="286/0327", idProveedor_Abarrote = 22, idProveedor_Carne = 22, idProveedor_FrutaVerdura = 22, idProveedor_Desechable = 22, idProveedor_Agua = 22, idProveedor_Platillo = 22, idProveedor_Tortilla = 22 },
new DatoRevisionExpress (){ folio ="286/0328", idProveedor_Abarrote = 22, idProveedor_Carne = 22, idProveedor_FrutaVerdura = 22, idProveedor_Desechable = 22, idProveedor_Agua = 22, idProveedor_Platillo = 22, idProveedor_Tortilla = 22 },
new DatoRevisionExpress (){ folio ="286/0329", idProveedor_Abarrote = 22, idProveedor_Carne = 22, idProveedor_FrutaVerdura = 22, idProveedor_Desechable = 22, idProveedor_Agua = 22, idProveedor_Platillo = 22, idProveedor_Tortilla = 22 },
new DatoRevisionExpress (){ folio ="287/0384", idProveedor_Abarrote = 22, idProveedor_Carne = 22, idProveedor_FrutaVerdura = 22, idProveedor_Desechable = 22, idProveedor_Agua = 22, idProveedor_Platillo = 22, idProveedor_Tortilla = 22 },
new DatoRevisionExpress (){ folio ="287/0385", idProveedor_Abarrote = 22, idProveedor_Carne = 22, idProveedor_FrutaVerdura = 22, idProveedor_Desechable = 22, idProveedor_Agua = 22, idProveedor_Platillo = 22, idProveedor_Tortilla = 22 },
new DatoRevisionExpress (){ folio ="287/0386", idProveedor_Abarrote = 22, idProveedor_Carne = 22, idProveedor_FrutaVerdura = 22, idProveedor_Desechable = 22, idProveedor_Agua = 22, idProveedor_Platillo = 22, idProveedor_Tortilla = 22 },
new DatoRevisionExpress (){ folio ="287/0387", idProveedor_Abarrote = 22, idProveedor_Carne = 22, idProveedor_FrutaVerdura = 22, idProveedor_Desechable = 22, idProveedor_Agua = 22, idProveedor_Platillo = 22, idProveedor_Tortilla = 22 },
new DatoRevisionExpress (){ folio ="288/0301", idProveedor_Abarrote = 22, idProveedor_Carne = 22, idProveedor_FrutaVerdura = 22, idProveedor_Desechable = 22, idProveedor_Agua = 22, idProveedor_Platillo = 22, idProveedor_Tortilla = 22 },
new DatoRevisionExpress (){ folio ="288/0302", idProveedor_Abarrote = 22, idProveedor_Carne = 22, idProveedor_FrutaVerdura = 22, idProveedor_Desechable = 22, idProveedor_Agua = 22, idProveedor_Platillo = 22, idProveedor_Tortilla = 22 },
new DatoRevisionExpress (){ folio ="290/0206", idProveedor_Abarrote = 22, idProveedor_Carne = 22, idProveedor_FrutaVerdura = 22, idProveedor_Desechable = 22, idProveedor_Agua = 22, idProveedor_Platillo = 22, idProveedor_Tortilla = 22 },
new DatoRevisionExpress (){ folio ="290/0207", idProveedor_Abarrote = 22, idProveedor_Carne = 22, idProveedor_FrutaVerdura = 22, idProveedor_Desechable = 22, idProveedor_Agua = 22, idProveedor_Platillo = 22, idProveedor_Tortilla = 22 },
new DatoRevisionExpress (){ folio ="298/0344", idProveedor_Abarrote = 22, idProveedor_Carne = 22, idProveedor_FrutaVerdura = 22, idProveedor_Desechable = 22, idProveedor_Agua = 22, idProveedor_Platillo = 22, idProveedor_Tortilla = 22 },
new DatoRevisionExpress (){ folio ="298/0345", idProveedor_Abarrote = 22, idProveedor_Carne = 22, idProveedor_FrutaVerdura = 22, idProveedor_Desechable = 22, idProveedor_Agua = 22, idProveedor_Platillo = 22, idProveedor_Tortilla = 22 },
new DatoRevisionExpress (){ folio ="298/0346", idProveedor_Abarrote = 22, idProveedor_Carne = 22, idProveedor_FrutaVerdura = 22, idProveedor_Desechable = 22, idProveedor_Agua = 22, idProveedor_Platillo = 22, idProveedor_Tortilla = 22 },
new DatoRevisionExpress (){ folio ="306/0319", idProveedor_Abarrote = 22, idProveedor_Carne = 22, idProveedor_FrutaVerdura = 22, idProveedor_Desechable = 22, idProveedor_Agua = 22, idProveedor_Platillo = 22, idProveedor_Tortilla = 22 },
new DatoRevisionExpress (){ folio ="306/0320", idProveedor_Abarrote = 22, idProveedor_Carne = 22, idProveedor_FrutaVerdura = 22, idProveedor_Desechable = 22, idProveedor_Agua = 22, idProveedor_Platillo = 22, idProveedor_Tortilla = 22 },
new DatoRevisionExpress (){ folio ="306/0321", idProveedor_Abarrote = 22, idProveedor_Carne = 22, idProveedor_FrutaVerdura = 22, idProveedor_Desechable = 22, idProveedor_Agua = 22, idProveedor_Platillo = 22, idProveedor_Tortilla = 22 },
new DatoRevisionExpress (){ folio ="306/0322", idProveedor_Abarrote = 22, idProveedor_Carne = 22, idProveedor_FrutaVerdura = 22, idProveedor_Desechable = 22, idProveedor_Agua = 22, idProveedor_Platillo = 22, idProveedor_Tortilla = 22 },
new DatoRevisionExpress (){ folio ="306/0323", idProveedor_Abarrote = 22, idProveedor_Carne = 22, idProveedor_FrutaVerdura = 22, idProveedor_Desechable = 22, idProveedor_Agua = 22, idProveedor_Platillo = 22, idProveedor_Tortilla = 22 },
new DatoRevisionExpress (){ folio ="306/0324", idProveedor_Abarrote = 22, idProveedor_Carne = 22, idProveedor_FrutaVerdura = 22, idProveedor_Desechable = 22, idProveedor_Agua = 22, idProveedor_Platillo = 22, idProveedor_Tortilla = 22 },
new DatoRevisionExpress (){ folio ="306/0325", idProveedor_Abarrote = 22, idProveedor_Carne = 22, idProveedor_FrutaVerdura = 22, idProveedor_Desechable = 22, idProveedor_Agua = 22, idProveedor_Platillo = 22, idProveedor_Tortilla = 22 },
new DatoRevisionExpress (){ folio ="306/0326", idProveedor_Abarrote = 22, idProveedor_Carne = 22, idProveedor_FrutaVerdura = 22, idProveedor_Desechable = 22, idProveedor_Agua = 22, idProveedor_Platillo = 22, idProveedor_Tortilla = 22 },
new DatoRevisionExpress (){ folio ="313/0326", idProveedor_Abarrote = 22, idProveedor_Carne = 22, idProveedor_FrutaVerdura = 22, idProveedor_Desechable = 22, idProveedor_Agua = 22, idProveedor_Platillo = 22, idProveedor_Tortilla = 22 },
new DatoRevisionExpress (){ folio ="313/0327", idProveedor_Abarrote = 22, idProveedor_Carne = 22, idProveedor_FrutaVerdura = 22, idProveedor_Desechable = 22, idProveedor_Agua = 22, idProveedor_Platillo = 22, idProveedor_Tortilla = 22 },
new DatoRevisionExpress (){ folio ="313/0328", idProveedor_Abarrote = 22, idProveedor_Carne = 22, idProveedor_FrutaVerdura = 22, idProveedor_Desechable = 22, idProveedor_Agua = 22, idProveedor_Platillo = 22, idProveedor_Tortilla = 22 },
new DatoRevisionExpress (){ folio ="317/0297", idProveedor_Abarrote = 22, idProveedor_Carne = 22, idProveedor_FrutaVerdura = 22, idProveedor_Desechable = 22, idProveedor_Agua = 22, idProveedor_Platillo = 22, idProveedor_Tortilla = 22 },
new DatoRevisionExpress (){ folio ="317/0298", idProveedor_Abarrote = 22, idProveedor_Carne = 22, idProveedor_FrutaVerdura = 22, idProveedor_Desechable = 22, idProveedor_Agua = 22, idProveedor_Platillo = 22, idProveedor_Tortilla = 22 },
new DatoRevisionExpress (){ folio ="319/0144", idProveedor_Abarrote = 22, idProveedor_Carne = 22, idProveedor_FrutaVerdura = 22, idProveedor_Desechable = 22, idProveedor_Agua = 22, idProveedor_Platillo = 22, idProveedor_Tortilla = 22 },
new DatoRevisionExpress (){ folio ="319/0145", idProveedor_Abarrote = 22, idProveedor_Carne = 22, idProveedor_FrutaVerdura = 22, idProveedor_Desechable = 22, idProveedor_Agua = 22, idProveedor_Platillo = 22, idProveedor_Tortilla = 22 },
new DatoRevisionExpress (){ folio ="319/0146", idProveedor_Abarrote = 22, idProveedor_Carne = 22, idProveedor_FrutaVerdura = 22, idProveedor_Desechable = 22, idProveedor_Agua = 22, idProveedor_Platillo = 22, idProveedor_Tortilla = 22 },
new DatoRevisionExpress (){ folio ="320/0266", idProveedor_Abarrote = 22, idProveedor_Carne = 22, idProveedor_FrutaVerdura = 22, idProveedor_Desechable = 22, idProveedor_Agua = 22, idProveedor_Platillo = 22, idProveedor_Tortilla = 22 },
new DatoRevisionExpress (){ folio ="320/0267", idProveedor_Abarrote = 22, idProveedor_Carne = 22, idProveedor_FrutaVerdura = 22, idProveedor_Desechable = 22, idProveedor_Agua = 22, idProveedor_Platillo = 22, idProveedor_Tortilla = 22 },
new DatoRevisionExpress (){ folio ="324/0186", idProveedor_Abarrote = 22, idProveedor_Carne = 22, idProveedor_FrutaVerdura = 22, idProveedor_Desechable = 22, idProveedor_Agua = 22, idProveedor_Platillo = 22, idProveedor_Tortilla = 22 },
new DatoRevisionExpress (){ folio ="324/0187", idProveedor_Abarrote = 22, idProveedor_Carne = 22, idProveedor_FrutaVerdura = 22, idProveedor_Desechable = 22, idProveedor_Agua = 22, idProveedor_Platillo = 22, idProveedor_Tortilla = 22 },
new DatoRevisionExpress (){ folio ="324/0188", idProveedor_Abarrote = 22, idProveedor_Carne = 22, idProveedor_FrutaVerdura = 22, idProveedor_Desechable = 22, idProveedor_Agua = 22, idProveedor_Platillo = 22, idProveedor_Tortilla = 22 },
new DatoRevisionExpress (){ folio ="334/0189", idProveedor_Abarrote = 22, idProveedor_Carne = 22, idProveedor_FrutaVerdura = 22, idProveedor_Desechable = 22, idProveedor_Agua = 22, idProveedor_Platillo = 22, idProveedor_Tortilla = 22 },
new DatoRevisionExpress (){ folio ="334/0190", idProveedor_Abarrote = 22, idProveedor_Carne = 22, idProveedor_FrutaVerdura = 22, idProveedor_Desechable = 22, idProveedor_Agua = 22, idProveedor_Platillo = 22, idProveedor_Tortilla = 22 },
new DatoRevisionExpress (){ folio ="334/0191", idProveedor_Abarrote = 22, idProveedor_Carne = 22, idProveedor_FrutaVerdura = 22, idProveedor_Desechable = 22, idProveedor_Agua = 22, idProveedor_Platillo = 22, idProveedor_Tortilla = 22 },
new DatoRevisionExpress (){ folio ="334/0192", idProveedor_Abarrote = 22, idProveedor_Carne = 22, idProveedor_FrutaVerdura = 22, idProveedor_Desechable = 22, idProveedor_Agua = 22, idProveedor_Platillo = 22, idProveedor_Tortilla = 22 },
new DatoRevisionExpress (){ folio ="334/0193", idProveedor_Abarrote = 22, idProveedor_Carne = 22, idProveedor_FrutaVerdura = 22, idProveedor_Desechable = 22, idProveedor_Agua = 22, idProveedor_Platillo = 22, idProveedor_Tortilla = 22 },
new DatoRevisionExpress (){ folio ="375/0205", idProveedor_Abarrote = 22, idProveedor_Carne = 22, idProveedor_FrutaVerdura = 22, idProveedor_Desechable = 22, idProveedor_Agua = 22, idProveedor_Platillo = 22, idProveedor_Tortilla = 22 },
new DatoRevisionExpress (){ folio ="375/0206", idProveedor_Abarrote = 22, idProveedor_Carne = 22, idProveedor_FrutaVerdura = 22, idProveedor_Desechable = 22, idProveedor_Agua = 22, idProveedor_Platillo = 22, idProveedor_Tortilla = 22 },
new DatoRevisionExpress (){ folio ="422/0191", idProveedor_Abarrote = 22, idProveedor_Carne = 22, idProveedor_FrutaVerdura = 22, idProveedor_Desechable = 22, idProveedor_Agua = 22, idProveedor_Platillo = 22, idProveedor_Tortilla = 22 },
new DatoRevisionExpress (){ folio ="422/0192", idProveedor_Abarrote = 22, idProveedor_Carne = 22, idProveedor_FrutaVerdura = 22, idProveedor_Desechable = 22, idProveedor_Agua = 22, idProveedor_Platillo = 22, idProveedor_Tortilla = 22 },
new DatoRevisionExpress (){ folio ="426/0173", idProveedor_Abarrote = 22, idProveedor_Carne = 22, idProveedor_FrutaVerdura = 22, idProveedor_Desechable = 22, idProveedor_Agua = 22, idProveedor_Platillo = 22, idProveedor_Tortilla = 22 },
new DatoRevisionExpress (){ folio ="426/0174", idProveedor_Abarrote = 22, idProveedor_Carne = 22, idProveedor_FrutaVerdura = 22, idProveedor_Desechable = 22, idProveedor_Agua = 22, idProveedor_Platillo = 22, idProveedor_Tortilla = 22 },
new DatoRevisionExpress (){ folio ="426/0175", idProveedor_Abarrote = 22, idProveedor_Carne = 22, idProveedor_FrutaVerdura = 22, idProveedor_Desechable = 22, idProveedor_Agua = 22, idProveedor_Platillo = 22, idProveedor_Tortilla = 22 },
new DatoRevisionExpress (){ folio ="426/0176", idProveedor_Abarrote = 22, idProveedor_Carne = 22, idProveedor_FrutaVerdura = 22, idProveedor_Desechable = 22, idProveedor_Agua = 22, idProveedor_Platillo = 22, idProveedor_Tortilla = 22 },
new DatoRevisionExpress (){ folio ="428/0177", idProveedor_Abarrote = 22, idProveedor_Carne = 22, idProveedor_FrutaVerdura = 22, idProveedor_Desechable = 22, idProveedor_Agua = 22, idProveedor_Platillo = 22, idProveedor_Tortilla = 22 },
new DatoRevisionExpress (){ folio ="428/0178", idProveedor_Abarrote = 22, idProveedor_Carne = 22, idProveedor_FrutaVerdura = 22, idProveedor_Desechable = 22, idProveedor_Agua = 22, idProveedor_Platillo = 22, idProveedor_Tortilla = 22 },
new DatoRevisionExpress (){ folio ="428/0179", idProveedor_Abarrote = 22, idProveedor_Carne = 22, idProveedor_FrutaVerdura = 22, idProveedor_Desechable = 22, idProveedor_Agua = 22, idProveedor_Platillo = 22, idProveedor_Tortilla = 22 },
new DatoRevisionExpress (){ folio ="429/0176", idProveedor_Abarrote = 22, idProveedor_Carne = 22, idProveedor_FrutaVerdura = 22, idProveedor_Desechable = 22, idProveedor_Agua = 22, idProveedor_Platillo = 22, idProveedor_Tortilla = 22 },
new DatoRevisionExpress (){ folio ="429/0177", idProveedor_Abarrote = 22, idProveedor_Carne = 22, idProveedor_FrutaVerdura = 22, idProveedor_Desechable = 22, idProveedor_Agua = 22, idProveedor_Platillo = 22, idProveedor_Tortilla = 22 },
new DatoRevisionExpress (){ folio ="429/0178", idProveedor_Abarrote = 22, idProveedor_Carne = 22, idProveedor_FrutaVerdura = 22, idProveedor_Desechable = 22, idProveedor_Agua = 22, idProveedor_Platillo = 22, idProveedor_Tortilla = 22 },
new DatoRevisionExpress (){ folio ="449/0131", idProveedor_Abarrote = 22, idProveedor_Carne = 22, idProveedor_FrutaVerdura = 22, idProveedor_Desechable = 22, idProveedor_Agua = 22, idProveedor_Platillo = 22, idProveedor_Tortilla = 22 },
new DatoRevisionExpress (){ folio ="449/0132", idProveedor_Abarrote = 22, idProveedor_Carne = 22, idProveedor_FrutaVerdura = 22, idProveedor_Desechable = 22, idProveedor_Agua = 22, idProveedor_Platillo = 22, idProveedor_Tortilla = 22 },
new DatoRevisionExpress (){ folio ="449/0133", idProveedor_Abarrote = 22, idProveedor_Carne = 22, idProveedor_FrutaVerdura = 22, idProveedor_Desechable = 22, idProveedor_Agua = 22, idProveedor_Platillo = 22, idProveedor_Tortilla = 22 },
new DatoRevisionExpress (){ folio ="449/0134", idProveedor_Abarrote = 22, idProveedor_Carne = 22, idProveedor_FrutaVerdura = 22, idProveedor_Desechable = 22, idProveedor_Agua = 22, idProveedor_Platillo = 22, idProveedor_Tortilla = 22 },
new DatoRevisionExpress (){ folio ="449/0135", idProveedor_Abarrote = 22, idProveedor_Carne = 22, idProveedor_FrutaVerdura = 22, idProveedor_Desechable = 22, idProveedor_Agua = 22, idProveedor_Platillo = 22, idProveedor_Tortilla = 22 },
new DatoRevisionExpress (){ folio ="449/0136", idProveedor_Abarrote = 22, idProveedor_Carne = 22, idProveedor_FrutaVerdura = 22, idProveedor_Desechable = 22, idProveedor_Agua = 22, idProveedor_Platillo = 22, idProveedor_Tortilla = 22 },
new DatoRevisionExpress (){ folio ="449/0137", idProveedor_Abarrote = 22, idProveedor_Carne = 22, idProveedor_FrutaVerdura = 22, idProveedor_Desechable = 22, idProveedor_Agua = 22, idProveedor_Platillo = 22, idProveedor_Tortilla = 22 },
new DatoRevisionExpress (){ folio ="449/0138", idProveedor_Abarrote = 22, idProveedor_Carne = 22, idProveedor_FrutaVerdura = 22, idProveedor_Desechable = 22, idProveedor_Agua = 22, idProveedor_Platillo = 22, idProveedor_Tortilla = 22 },
new DatoRevisionExpress (){ folio ="451/0116", idProveedor_Abarrote = 22, idProveedor_Carne = 22, idProveedor_FrutaVerdura = 22, idProveedor_Desechable = 22, idProveedor_Agua = 22, idProveedor_Platillo = 22, idProveedor_Tortilla = 22 },
new DatoRevisionExpress (){ folio ="451/0117", idProveedor_Abarrote = 22, idProveedor_Carne = 22, idProveedor_FrutaVerdura = 22, idProveedor_Desechable = 22, idProveedor_Agua = 22, idProveedor_Platillo = 22, idProveedor_Tortilla = 22 },
new DatoRevisionExpress (){ folio ="451/0118", idProveedor_Abarrote = 22, idProveedor_Carne = 22, idProveedor_FrutaVerdura = 22, idProveedor_Desechable = 22, idProveedor_Agua = 22, idProveedor_Platillo = 22, idProveedor_Tortilla = 22 },
new DatoRevisionExpress (){ folio ="451/0119", idProveedor_Abarrote = 22, idProveedor_Carne = 22, idProveedor_FrutaVerdura = 22, idProveedor_Desechable = 22, idProveedor_Agua = 22, idProveedor_Platillo = 22, idProveedor_Tortilla = 22 },
new DatoRevisionExpress (){ folio ="451/0120", idProveedor_Abarrote = 22, idProveedor_Carne = 22, idProveedor_FrutaVerdura = 22, idProveedor_Desechable = 22, idProveedor_Agua = 22, idProveedor_Platillo = 22, idProveedor_Tortilla = 22 },
new DatoRevisionExpress (){ folio ="452/0109", idProveedor_Abarrote = 22, idProveedor_Carne = 22, idProveedor_FrutaVerdura = 22, idProveedor_Desechable = 22, idProveedor_Agua = 22, idProveedor_Platillo = 22, idProveedor_Tortilla = 22 },
new DatoRevisionExpress (){ folio ="452/0110", idProveedor_Abarrote = 22, idProveedor_Carne = 22, idProveedor_FrutaVerdura = 22, idProveedor_Desechable = 22, idProveedor_Agua = 22, idProveedor_Platillo = 22, idProveedor_Tortilla = 22 },
new DatoRevisionExpress (){ folio ="452/0111", idProveedor_Abarrote = 22, idProveedor_Carne = 22, idProveedor_FrutaVerdura = 22, idProveedor_Desechable = 22, idProveedor_Agua = 22, idProveedor_Platillo = 22, idProveedor_Tortilla = 22 },
new DatoRevisionExpress (){ folio ="452/0112", idProveedor_Abarrote = 22, idProveedor_Carne = 22, idProveedor_FrutaVerdura = 22, idProveedor_Desechable = 22, idProveedor_Agua = 22, idProveedor_Platillo = 22, idProveedor_Tortilla = 22 },
new DatoRevisionExpress (){ folio ="452/0113", idProveedor_Abarrote = 22, idProveedor_Carne = 22, idProveedor_FrutaVerdura = 22, idProveedor_Desechable = 22, idProveedor_Agua = 22, idProveedor_Platillo = 22, idProveedor_Tortilla = 22 },
new DatoRevisionExpress (){ folio ="452/0114", idProveedor_Abarrote = 22, idProveedor_Carne = 22, idProveedor_FrutaVerdura = 22, idProveedor_Desechable = 22, idProveedor_Agua = 22, idProveedor_Platillo = 22, idProveedor_Tortilla = 22 },
new DatoRevisionExpress (){ folio ="453/0112", idProveedor_Abarrote = 22, idProveedor_Carne = 22, idProveedor_FrutaVerdura = 22, idProveedor_Desechable = 22, idProveedor_Agua = 22, idProveedor_Platillo = 22, idProveedor_Tortilla = 22 },
new DatoRevisionExpress (){ folio ="453/0113", idProveedor_Abarrote = 22, idProveedor_Carne = 22, idProveedor_FrutaVerdura = 22, idProveedor_Desechable = 22, idProveedor_Agua = 22, idProveedor_Platillo = 22, idProveedor_Tortilla = 22 },
new DatoRevisionExpress (){ folio ="453/0114", idProveedor_Abarrote = 22, idProveedor_Carne = 22, idProveedor_FrutaVerdura = 22, idProveedor_Desechable = 22, idProveedor_Agua = 22, idProveedor_Platillo = 22, idProveedor_Tortilla = 22 },
new DatoRevisionExpress (){ folio ="453/0115", idProveedor_Abarrote = 22, idProveedor_Carne = 22, idProveedor_FrutaVerdura = 22, idProveedor_Desechable = 22, idProveedor_Agua = 22, idProveedor_Platillo = 22, idProveedor_Tortilla = 22 },
new DatoRevisionExpress (){ folio ="453/0116", idProveedor_Abarrote = 22, idProveedor_Carne = 22, idProveedor_FrutaVerdura = 22, idProveedor_Desechable = 22, idProveedor_Agua = 22, idProveedor_Platillo = 22, idProveedor_Tortilla = 22 },
new DatoRevisionExpress (){ folio ="453/0117", idProveedor_Abarrote = 22, idProveedor_Carne = 22, idProveedor_FrutaVerdura = 22, idProveedor_Desechable = 22, idProveedor_Agua = 22, idProveedor_Platillo = 22, idProveedor_Tortilla = 22 },
new DatoRevisionExpress (){ folio ="459/0095", idProveedor_Abarrote = 22, idProveedor_Carne = 22, idProveedor_FrutaVerdura = 22, idProveedor_Desechable = 22, idProveedor_Agua = 22, idProveedor_Platillo = 22, idProveedor_Tortilla = 22 },
new DatoRevisionExpress (){ folio ="459/0096", idProveedor_Abarrote = 22, idProveedor_Carne = 22, idProveedor_FrutaVerdura = 22, idProveedor_Desechable = 22, idProveedor_Agua = 22, idProveedor_Platillo = 22, idProveedor_Tortilla = 22 },
new DatoRevisionExpress (){ folio ="459/0097", idProveedor_Abarrote = 22, idProveedor_Carne = 22, idProveedor_FrutaVerdura = 22, idProveedor_Desechable = 22, idProveedor_Agua = 22, idProveedor_Platillo = 22, idProveedor_Tortilla = 22 },
new DatoRevisionExpress (){ folio ="459/0098", idProveedor_Abarrote = 22, idProveedor_Carne = 22, idProveedor_FrutaVerdura = 22, idProveedor_Desechable = 22, idProveedor_Agua = 22, idProveedor_Platillo = 22, idProveedor_Tortilla = 22 },
new DatoRevisionExpress (){ folio ="459/0099", idProveedor_Abarrote = 22, idProveedor_Carne = 22, idProveedor_FrutaVerdura = 22, idProveedor_Desechable = 22, idProveedor_Agua = 22, idProveedor_Platillo = 22, idProveedor_Tortilla = 22 },
new DatoRevisionExpress (){ folio ="459/0100", idProveedor_Abarrote = 22, idProveedor_Carne = 22, idProveedor_FrutaVerdura = 22, idProveedor_Desechable = 22, idProveedor_Agua = 22, idProveedor_Platillo = 22, idProveedor_Tortilla = 22 },
new DatoRevisionExpress (){ folio ="459/0101", idProveedor_Abarrote = 22, idProveedor_Carne = 22, idProveedor_FrutaVerdura = 22, idProveedor_Desechable = 22, idProveedor_Agua = 22, idProveedor_Platillo = 22, idProveedor_Tortilla = 22 },
new DatoRevisionExpress (){ folio ="459/0102", idProveedor_Abarrote = 22, idProveedor_Carne = 22, idProveedor_FrutaVerdura = 22, idProveedor_Desechable = 22, idProveedor_Agua = 22, idProveedor_Platillo = 22, idProveedor_Tortilla = 22 },
new DatoRevisionExpress (){ folio ="461/0069", idProveedor_Abarrote = 22, idProveedor_Carne = 22, idProveedor_FrutaVerdura = 22, idProveedor_Desechable = 22, idProveedor_Agua = 22, idProveedor_Platillo = 22, idProveedor_Tortilla = 22 },
new DatoRevisionExpress (){ folio ="461/0070", idProveedor_Abarrote = 22, idProveedor_Carne = 22, idProveedor_FrutaVerdura = 22, idProveedor_Desechable = 22, idProveedor_Agua = 22, idProveedor_Platillo = 22, idProveedor_Tortilla = 22 },
new DatoRevisionExpress (){ folio ="461/0071", idProveedor_Abarrote = 22, idProveedor_Carne = 22, idProveedor_FrutaVerdura = 22, idProveedor_Desechable = 22, idProveedor_Agua = 22, idProveedor_Platillo = 22, idProveedor_Tortilla = 22 },
new DatoRevisionExpress (){ folio ="461/0072", idProveedor_Abarrote = 22, idProveedor_Carne = 22, idProveedor_FrutaVerdura = 22, idProveedor_Desechable = 22, idProveedor_Agua = 22, idProveedor_Platillo = 22, idProveedor_Tortilla = 22 },
new DatoRevisionExpress (){ folio ="461/0073", idProveedor_Abarrote = 22, idProveedor_Carne = 22, idProveedor_FrutaVerdura = 22, idProveedor_Desechable = 22, idProveedor_Agua = 22, idProveedor_Platillo = 22, idProveedor_Tortilla = 22 },
new DatoRevisionExpress (){ folio ="461/0074", idProveedor_Abarrote = 22, idProveedor_Carne = 22, idProveedor_FrutaVerdura = 22, idProveedor_Desechable = 22, idProveedor_Agua = 22, idProveedor_Platillo = 22, idProveedor_Tortilla = 22 },
new DatoRevisionExpress (){ folio ="461/0075", idProveedor_Abarrote = 22, idProveedor_Carne = 22, idProveedor_FrutaVerdura = 22, idProveedor_Desechable = 22, idProveedor_Agua = 22, idProveedor_Platillo = 22, idProveedor_Tortilla = 22 },
new DatoRevisionExpress (){ folio ="461/0076", idProveedor_Abarrote = 22, idProveedor_Carne = 22, idProveedor_FrutaVerdura = 22, idProveedor_Desechable = 22, idProveedor_Agua = 22, idProveedor_Platillo = 22, idProveedor_Tortilla = 22 },
new DatoRevisionExpress (){ folio ="462/0086", idProveedor_Abarrote = 22, idProveedor_Carne = 22, idProveedor_FrutaVerdura = 22, idProveedor_Desechable = 22, idProveedor_Agua = 22, idProveedor_Platillo = 22, idProveedor_Tortilla = 22 },
new DatoRevisionExpress (){ folio ="462/0087", idProveedor_Abarrote = 22, idProveedor_Carne = 22, idProveedor_FrutaVerdura = 22, idProveedor_Desechable = 22, idProveedor_Agua = 22, idProveedor_Platillo = 22, idProveedor_Tortilla = 22 },
new DatoRevisionExpress (){ folio ="462/0088", idProveedor_Abarrote = 22, idProveedor_Carne = 22, idProveedor_FrutaVerdura = 22, idProveedor_Desechable = 22, idProveedor_Agua = 22, idProveedor_Platillo = 22, idProveedor_Tortilla = 22 },
new DatoRevisionExpress (){ folio ="462/0089", idProveedor_Abarrote = 22, idProveedor_Carne = 22, idProveedor_FrutaVerdura = 22, idProveedor_Desechable = 22, idProveedor_Agua = 22, idProveedor_Platillo = 22, idProveedor_Tortilla = 22 },


            };

            /*
         
             */
            LBL.Text = "<ul>";
            foreach (DatoRevisionExpress sol in solicitudesARevisar)
            {
                LBL.Text += $"<li>{sol.folio}";
                try
                {
                    alimentacionEntities ctx = new alimentacionEntities();
                    solicitud_articulos solicitud = ctx.solicitud_articulos.Where(s => s.folio.Equals(sol.folio)).FirstOrDefault();
                    if (solicitud != null)
                    {
                        //Procesar relación Proveedor - Solicitud - Categoría
                        foreach (solicitud_proveedores solProv in solicitud.solicitud_proveedores.ToList())
                        {
                            ctx.solicitud_proveedores.Remove(solProv);
                        }
                        ctx.SaveChanges();
                        ;
                        if (solicitud.solicitud_art_details.Where(a => a.cat_licitacion.idtipocategoria == (int)AdminConstantes.TipoCategoria.ID_ABARROTE).Count() > 0)
                        {
                            //Tiene abarrote
                            solicitud.solicitud_proveedores.Add(CrearRelacion(sol.idProveedor_Abarrote, (int)AdminConstantes.TipoCategoria.ID_ABARROTE));
                            foreach (solicitud_art_detail solDetalle in solicitud.solicitud_art_details.Where(a => a.cat_licitacion.idtipocategoria == (int)AdminConstantes.TipoCategoria.ID_ABARROTE).ToList())
                            {
                                solDetalle.idProveedorAsignado = sol.idProveedor_Abarrote;
                            }
                        }
                        if (solicitud.solicitud_art_details.Where(a => a.cat_licitacion.idtipocategoria == (int)AdminConstantes.TipoCategoria.ID_AGUA).Count() > 0)
                        {
                            //Tiene agua
                            solicitud.solicitud_proveedores.Add(CrearRelacion(sol.idProveedor_Agua, (int)AdminConstantes.TipoCategoria.ID_AGUA));
                            foreach (solicitud_art_detail solDetalle in solicitud.solicitud_art_details.Where(a => a.cat_licitacion.idtipocategoria == (int)AdminConstantes.TipoCategoria.ID_AGUA).ToList())
                            {
                                solDetalle.idProveedorAsignado = sol.idProveedor_Agua;
                            }
                        }
                        if (solicitud.solicitud_art_details.Where(a => a.cat_licitacion.idtipocategoria == (int)AdminConstantes.TipoCategoria.ID_CARNES).Count() > 0)
                        {
                            //Tiene carnes
                            solicitud.solicitud_proveedores.Add(CrearRelacion(sol.idProveedor_Carne, (int)AdminConstantes.TipoCategoria.ID_CARNES));
                            foreach (solicitud_art_detail solDetalle in solicitud.solicitud_art_details.Where(a => a.cat_licitacion.idtipocategoria == (int)AdminConstantes.TipoCategoria.ID_CARNES).ToList())
                            {
                                solDetalle.idProveedorAsignado = sol.idProveedor_Carne;
                            }

                        }
                        if (solicitud.solicitud_art_details.Where(a => a.cat_licitacion.idtipocategoria == (int)AdminConstantes.TipoCategoria.ID_DESECHABLES).Count() > 0)
                        {
                            //Tiene desechables
                            solicitud.solicitud_proveedores.Add(CrearRelacion(sol.idProveedor_Desechable, (int)AdminConstantes.TipoCategoria.ID_DESECHABLES));
                            foreach (solicitud_art_detail solDetalle in solicitud.solicitud_art_details.Where(a => a.cat_licitacion.idtipocategoria == (int)AdminConstantes.TipoCategoria.ID_DESECHABLES).ToList())
                            {
                                solDetalle.idProveedorAsignado = sol.idProveedor_Desechable;
                            }

                        }
                        if (solicitud.solicitud_art_details.Where(a => a.cat_licitacion.idtipocategoria == (int)AdminConstantes.TipoCategoria.ID_FRUTASYVERDURAS).Count() > 0)
                        {
                            //Tiene frutas
                            solicitud.solicitud_proveedores.Add(CrearRelacion(sol.idProveedor_FrutaVerdura, (int)AdminConstantes.TipoCategoria.ID_FRUTASYVERDURAS));
                            foreach (solicitud_art_detail solDetalle in solicitud.solicitud_art_details.Where(a => a.cat_licitacion.idtipocategoria == (int)AdminConstantes.TipoCategoria.ID_FRUTASYVERDURAS).ToList())
                            {
                                solDetalle.idProveedorAsignado = sol.idProveedor_FrutaVerdura;
                            }

                        }
                        if (solicitud.solicitud_art_details.Where(a => a.cat_licitacion.idtipocategoria == (int)AdminConstantes.TipoCategoria.ID_TORTILLA).Count() > 0)
                        {
                            //Tiene ID_TORTILLA
                            solicitud.solicitud_proveedores.Add(CrearRelacion(sol.idProveedor_Tortilla, (int)AdminConstantes.TipoCategoria.ID_TORTILLA));
                            foreach (solicitud_art_detail solDetalle in solicitud.solicitud_art_details.Where(a => a.cat_licitacion.idtipocategoria == (int)AdminConstantes.TipoCategoria.ID_TORTILLA).ToList())
                            {
                                solDetalle.idProveedorAsignado = sol.idProveedor_Tortilla;
                            }

                        }
                        if (solicitud.solicitud_art_details.Where(a => a.cat_licitacion.idtipocategoria == (int)AdminConstantes.TipoCategoria.PLATILLOS).Count() > 0)
                        {
                            //Tiene PLATILLOS
                            solicitud.solicitud_proveedores.Add(CrearRelacion(sol.idProveedor_Platillo, (int)AdminConstantes.TipoCategoria.PLATILLOS));
                            foreach (solicitud_art_detail solDetalle in solicitud.solicitud_art_details.Where(a => a.cat_licitacion.idtipocategoria == (int)AdminConstantes.TipoCategoria.PLATILLOS).ToList())
                            {
                                solDetalle.idProveedorAsignado = sol.idProveedor_Platillo;
                            }
                        }
                        //Procesar el estatus de la solicitud
                        solicitud.enuso = false;
                        solicitud.status = (int)AdministrarEstatus.Estatus.Enviada_A_Provedor;
                        solicitud.revisoDabastecimientos = "AMADORP";//User.Identity.Name;

                        ctx.SaveChanges();
                        LBL.Text += $" PROCESADO CON ÉXITO";
                        AdministrarSeguimiento admon = new AdministrarSeguimiento();
                        admon.regSeguimientoSolicitud(AdministrarSeguimiento.TipoSeguimiento.Revisión_de_Solicitud, solicitud, "AMADORP", "REVISADA MEDIANTE EL PROCESO DE REVISIÓN EXPRESS");
                    }
                }
                catch (Exception ex)
                {
                    string aa = ex.ToString();
                    LBL.Text += $" ERROR: {aa}";
                }
                LBL.Text += "</li>";
            }
            LBL.Text += "</ul>";

        }
        protected solicitud_proveedores CrearRelacion(int idProveedor, int idCategoria)
        {
            solicitud_proveedores nuevaSolProvCa = new solicitud_proveedores();
            nuevaSolProvCa.idProveedor = idProveedor;
            nuevaSolProvCa.idCategoriaArticulo = idCategoria;
            nuevaSolProvCa.relacionadoDAntemano = true;
            nuevaSolProvCa.finalizado = false;
            nuevaSolProvCa.fechaRegistro = DateTime.Now;
            return nuevaSolProvCa;
        }
    }
}