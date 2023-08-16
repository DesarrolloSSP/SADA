using DLLalimentos;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace alimentos.Pruebas
{
    public partial class ModificarFirmasSolicitudes : System.Web.UI.Page
    {
        string parteDeObservaciones = "ABARROTES Y DESECHABLES";

        //INICIAL DE PRUEBA (PERO CON UNA SOLICITUD REAL): ====>REALIZADA (13/10/15)
        //string[] listadoFoliosAModificar = {"001/0028-D"};
        //string CargoSolicita = "IGUAL";
        //string Solicita = "IGUAL";

        //string CargoValida = "JEFA DE LA OFICINA DE ABASTECIMIENTO";
        //string Valida = "L.C. LUCÌA GABRIELA HERNÀNDEZ DE JESUS";

        //string CargoAutoriza = "DELEGADA ADMINISTRATIVA";
        //string Autoriza = "L.C. LAURA JÀCOME SANTAMARÌA";

        //string CargoVoBo = "SUBDELEGADA DE RECUROS MATERIALES Y SERVICIOS GENERALES";
        //string VoBo = "";
        //bool quitarParteJustificacion = true;


        //PRIMER GRUPO: ====>REALIZADA (13/10/15)
        //string[] listadoFoliosAModificar = { "002/0014-D", "025/0015-D", "155/0001-D", "029/0014-D", "003/0014-D", "001/0015-D", "004/0015-D", "006/0014-D", "007/0014-D", "057/0014-D", 
        //                                       "008/0016-D", "010/0014-D", "011/0014-D", "012/0015-D", "065/0014-D", "013/0014-D", "075/0014-D", "066/0014-D", "078/0014-D", "081/0014-D", 
        //                                       "079/0014-D", "009/0014-D", "085/0015-D", "077/0014-D", "014/0014-D", "015/0014-D", "016/0015-D", "017/0014-D", "089/0014-D", "087/0014-D", 
        //                                       "018/0014-D", "019/0014-D", "091/0015-D", "093/0014-D", "092/0015-D", "094/0014-D", "095/0014-D", "020/0014-D", "021/0014-D", "022/0014-D", 
        //                                       "024/0014-D", "153/0002-D", "159/0001-D", "002/0015-D", "025/0016-D", "155/0002-D", "029/0015-D", "003/0015-D", "001/0016-D", "005/0015-D", 
        //                                       "006/0015-D", "007/0015-D", "057/0015-D", "008/0017-D", "010/0015-D", "011/0015-D", "012/0016-D", "065/0015-D", "013/0015-D", "075/0015-D", 
        //                                       "066/0015-D", "078/0016-D", "081/0015-D", "079/0015-D", "009/0015-D", "085/0016-D", "077/0015-D", "014/0015-D", "015/0015-D", "016/0016-D", 
        //                                       "017/0015-D", "089/0015-D", "087/0015-D", "018/0015-D", "019/0015-D", "091/0016-D", "093/0015-D", "092/0016-D", "059/0039-D", "094/0015-D", 
        //                                       "095/0015-D", "020/0015-D", "021/0015-D", "022/0015-D", "024/0015-D", "164/0001-D", "163/0001-D", "154/0002-D", "002/0016-D", "025/0017-D", 
        //                                       "155/0003-D", "029/0016-D", "003/0016-D", "001/0017-D", "004/0017-D", "005/0016-D", "006/0016-D", "007/0016-D", "057/0016-D", "008/0018-D", 
        //                                       "010/0016-D", "011/0016-D", "012/0017-D", "065/0016-D", "013/0016-D", "075/0016-D", "066/0016-D", "081/0016-D", "079/0016-D", "009/0016-D", 
        //                                       "085/0017-D", "077/0016-D", "014/0016-D", "015/0016-D", "016/0017-D", "017/0016-D", "089/0016-D", "087/0016-D", "018/0016-D", "019/0016-D", 
        //                                       "091/0017-D", "093/0016-D", "092/0017-D", "059/0042-D", "094/0016-D", "095/0016-D", "020/0016-D", "021/0016-D", "022/0016-D", "024/0016-D", 
        //                                       "166/0001-D", "002/0017-D", "025/0018-D", "155/0004-D", "029/0017-D", "003/0017-D", "001/0018-D", "004/0018-D", "005/0017-D", "006/0017-D", 
        //                                       "007/0017-D", "057/0017-D", "008/0019-D", "010/0017-D", "011/0017-D", "012/0018-D", "065/0017-D", "013/0017-D", "075/0017-D", "066/0017-D", 
        //                                       "081/0017-D", "079/0017-D", "009/0017-D", "085/0018-D", "080/0010-D", "077/0017-D", "014/0017-D", "015/0017-D", "016/0018-D", "017/0017-D", 
        //                                       "089/0017-D", "087/0017-D", "018/0017-D", "019/0017-D", "091/0018-D", "093/0017-D", "092/0018-D", "094/0017-D", "095/0017-D", "020/0017-D", 
        //                                       "021/0017-D", "022/0017-D", "023/0010-D", "024/0017-D", "156/0008-D", "002/0018-D", "025/0019-D", "155/0005-D", "029/0018-D", "003/0018-D", 
        //                                       "001/0019-D", "004/0019-D", "005/0018-D", "006/0018-D", "057/0018-D", "008/0021-D", "010/0018-D", "011/0018-D", "012/0019-D", "065/0018-D", 
        //                                       "013/0018-D", "075/0018-D", "066/0018-D", "078/0018-D", "079/0019-D", "009/0018-D", "085/0019-D", "080/0011-D", "077/0018-D", "014/0018-D", 
        //                                       "015/0018-D", "016/0019-D", "017/0018-D", "089/0018-D", "087/0018-D", "018/0018-D", "019/0018-D", "091/0019-D", "093/0018-D", "092/0019-D", 
        //                                       "059/0046-D", "094/0018-D", "095/0018-D", "020/0018-D", "021/0018-D", "022/0018-D", "023/0011-D", "024/0018-D", "172/0001-D", "002/0019-D", 
        //                                       "025/0020-D", "155/0006-D", "029/0019-D", "003/0019-D", "001/0020-D", "004/0020-D", "005/0019-D", "006/0019-D", "057/0019-D", "008/0022-D", 
        //                                       "010/0019-D", "011/0019-D", "012/0020-D", "065/0019-D", "013/0019-D", "075/0019-D", "066/0019-D", "078/0019-D", "079/0020-D", "009/0019-D", 
        //                                       "181/0002-D", "085/0020-D", "080/0012-D", "077/0019-D", "014/0019-D", "015/0019-D", "016/0020-D", "017/0019-D", "089/0019-D", "087/0019-D", 
        //                                       "018/0019-D", "019/0019-D", "091/0020-D", "093/0019-D", "092/0020-D", "094/0019-D", "095/0019-D", "020/0019-D", "021/0019-D", "022/0019-D", 
        //                                       "024/0019-D", "187/0002-D", "180/0001-D", "153/0002-D", "002/0020-D", "025/0021-D", "155/0007-D", "029/0020-D", "003/0020-D", "001/0021-D", 
        //                                       "004/0021-D", "005/0020-D", "006/0020-D", "007/0020-D", "057/0020-D", "008/0023-D", "010/0020-D", "011/0020-D", "012/0021-D", "065/0020-D", 
        //                                       "013/0020-D", "075/0020-D", "066/0020-D", "078/0020-D", "079/0021-D", "009/0020-D", "183/0001-D", "085/0021-D", "080/0013-D", "077/0020-D", 
        //                                       "014/0020-D", "015/0020-D", "016/0021-D", "017/0020-D", "089/0020-D", "087/0020-D", "018/0020-D", "019/0020-D", "091/0021-D", "093/0020-D", 
        //                                       "092/0021-D", "094/0020-D", "095/0020-D", "020/0020-D", "021/0020-D", "023/0012-D", "024/0020-D", "182/0012-D", "167/0001-D", "167/0002-D", 
        //                                       "167/0003-D", "174/0001-D", "163/0002-D", "189/0001-D", "002/0021-D", "025/0022-D", "155/0008-D", "029/0021-D", "003/0021-D", "001/0022-D", 
        //                                       "004/0022-D", "004/0023-D", "005/0021-D", "006/0021-D", "007/0021-D", "057/0021-D", "008/0024-D", "010/0021-D", "011/0021-D", "012/0022-D", 
        //                                       "065/0021-D", "013/0021-D", "075/0021-D", "066/0021-D", "078/0021-D", "079/0022-D", "009/0021-D", "183/0002-D", "085/0022-D", "080/0014-D", 
        //                                       "077/0021-D", "014/0021-D", "015/0021-D", "016/0022-D", "017/0021-D", "089/0021-D", "087/0021-D", "018/0021-D", "019/0021-D", "091/0022-D", 
        //                                       "093/0021-D", "092/0022-D", "094/0021-D", "095/0021-D", "020/0021-D", "021/0021-D", "022/0021-D", "024/0021-D", "177/0001-D", "187/0003-D", 
        //                                       "193/0002-D", "002/0022-D", "025/0023-D", "155/0009-D", "029/0022-D", "003/0022-D", "001/0023-D", "004/0024-D", "004/0025-D", "005/0022-D", 
        //                                       "006/0022-D", "007/0022-D", "057/0022-D", "008/0025-D", "010/0022-D", "011/0022-D", "012/0023-D", "065/0022-D", "013/0022-D", "075/0022-D", 
        //                                       "066/0022-D", "078/0022-D", "079/0023-D", "009/0022-D", "183/0003-D", "085/0023-D", "080/0015-D", "014/0022-D", "015/0022-D", "016/0023-D", 
        //                                       "017/0022-D", "089/0022-D", "087/0022-D", "018/0022-D", "019/0022-D", "091/0023-D", "093/0022-D", "092/0023-D", "094/0022-D", "095/0022-D", 
        //                                       "020/0022-D", "021/0022-D", "023/0013-D", "024/0022-D", "199/0001-D", "200/0001-D", "002/0023-D", "025/0024-D", "155/0010-D", "029/0023-D", 
        //                                       "003/0023-D", "001/0024-D", "004/0026-D", "005/0023-D", "006/0023-D", "007/0023-D", "057/0023-D", "008/0026-D", "010/0023-D", "011/0023-D", 
        //                                       "012/0024-D", "065/0023-D", "013/0023-D", "075/0023-D", "066/0023-D", "078/0023-D", "079/0024-D", "009/0023-D", "183/0004-D", "085/0024-D", 
        //                                       "080/0016-D", "077/0023-D", "014/0023-D", "015/0023-D", "016/0024-D", "017/0023-D", "089/0023-D", "087/0023-D", "018/0023-D", "019/0023-D", 
        //                                       "091/0024-D", "093/0023-D", "092/0024-D", "094/0023-D", "095/0023-D", "020/0023-D", "021/0023-D", "022/0023-D", "024/0023-D", "203/0001-D", 
        //                                       "197/0001-D", "202/0001-D", "208/0001-D", "198/0001-D", "189/0003-D", "002/0024-D", "025/0025-D", "155/0011-D", "029/0024-D", "003/0024-D", 
        //                                       "001/0025-D", "004/0027-D", "005/0024-D", "006/0024-D", "007/0024-D", "057/0024-D", "008/0027-D", "010/0024-D", "011/0024-D", "012/0025-D", 
        //                                       "065/0024-D", "013/0024-D", "075/0024-D", "066/0024-D", "078/0024-D", "079/0025-D", "009/0024-D", "183/0005-D", "085/0025-D", "080/0017-D", 
        //                                       "077/0024-D", "014/0024-D", "015/0024-D", "016/0025-D", "017/0024-D", "089/0024-D", "087/0024-D", "018/0024-D", "019/0025-D", "091/0025-D", 
        //                                       "093/0024-D", "092/0025-D", "094/0024-D", "095/0024-D", "020/0024-D", "021/0024-D", "022/0024-D", "023/0014-D", "024/0024-D", "182/0005-D", 
        //                                       "189/0004-D", "002/0025-D", "025/0026-D", "155/0012-D", "029/0025-D", "003/0025-D", "001/0026-D", "004/0030-D", "004/0033-D", "005/0025-D", 
        //                                       "006/0025-D", "007/0025-D", "057/0025-D", "008/0028-D", "010/0025-D", "011/0025-D", "012/0026-D", "065/0025-D", "013/0025-D", "075/0025-D", 
        //                                       "066/0025-D", "078/0025-D", "079/0026-D", "009/0025-D", "183/0006-D", "085/0026-D", "080/0018-D", "077/0025-D", "014/0025-D", "016/0026-D", 
        //                                       "017/0025-D", "089/0025-D", "087/0025-D", "018/0025-D", "019/0026-D", "091/0026-D", "093/0025-D", "092/0026-D", "094/0025-D", "095/0025-D", 
        //                                       "020/0025-D", "021/0025-D", "022/0025-D", "024/0025-D", "209/0001-D", "209/0002-D", "197/0003-D", "189/0005-D" };
        //string CargoSolicita = "IGUAL";
        //string Solicita = "IGUAL";

        //string Valida = "L.C. LUCÌA GABRIELA HERNÀNDEZ DE JESUS";
        //string CargoValida = "JEFA DE LA OFICINA DE ABASTECIMIENTO";

        //string CargoAutoriza = "DELEGADO ADMINISTRATIVO";
        //string Autoriza = "C.P. ALEJO CABRERA CRUZ";

        //string CargoVoBo = "SUBDELEGADA DE RECUROS MATERIALES Y SERVICIOS GENERALES";
        //string VoBo = "L.C. LAURA JÀCOME SANTAMARÌA";

        //bool quitarParteJustificacion = false;
        ///************************************/

        //SEGUNDO GRUPO: ====>REALIZADA (13/10/15)
        //string[] listadoFoliosAModificar = { "002/0026-D", "025/0027-D", "155/0013-D", "029/0026-D", "003/0026-D", "004/0035-D", "005/0026-D", "006/0026-D", "007/0026-D", 
        //                                       "057/0026-D", "008/0029-D", "010/0026-D", "011/0026-D", "012/0027-D", "065/0026-D", "013/0026-D", "075/0026-D", "066/0026-D", "078/0026-D", 
        //                                       "079/0027-D", "009/0026-D", "183/0007-D", "085/0027-D", "080/0019-D", "077/0026-D", "014/0026-D", "016/0027-D", "017/0026-D", "089/0026-D", 
        //                                       "087/0026-D", "018/0026-D", "019/0027-D", "091/0027-D", "093/0026-D", "092/0027-D", "094/0026-D", "095/0026-D", "020/0026-D", "021/0026-D", 
        //                                       "022/0026-D", "023/0015-D", "024/0026-D", "209/0003-D", "163/0005-D", "002/0027-D", "025/0028-D", "155/0014-D", "029/0027-D", "003/0027-D",
        //                                       "001/0030-D", "004/0038-D", "005/0027-D", "006/0027-D", "007/0027-D", "057/0027-D", "008/0030-D", "010/0027-D", "011/0027-D", "012/0028-D", 
        //                                       "065/0027-D", "013/0027-D", "075/0027-D", "066/0027-D", "078/0027-D", "079/0028-D", "009/0027-D", "183/0008-D", "080/0020-D", "077/0027-D", 
        //                                       "014/0027-D", "016/0028-D", "017/0027-D", "089/0027-D", "087/0027-D", "018/0027-D", "019/0028-D", "091/0028-D", "093/0027-D", "092/0028-D", 
        //                                       "094/0027-D", "095/0027-D", "020/0027-D", "021/0027-D", "022/0027-D", "024/0027-D", "221/0001-D", "221/0002-D" };
        //string CargoSolicita = "IGUAL";
        //string Solicita = "IGUAL";

        //string CargoValida = "JEFA DE LA OFICINA DE ABASTECIMIENTO";
        //string Valida = "L.C. LUCÌA GABRIELA HERNÀNDEZ DE JESUS";

        //string CargoAutoriza = "DELEGADA ADMINISTRATIVA";
        //string Autoriza = "L.C. LAURA JÀCOME SANTAMARÌA";

        //string CargoVoBo = "SUBDELEGADA DE RECUROS MATERIALES Y SERVICIOS GENERALES";
        //string VoBo = "";
        //bool quitarParteJustificacion = false;

        /************************************/

        ////TERCER GRUPO: ====>REALIZADA (13/10/15)
        //string[] listadoFoliosAModificar = { "088/0047-D", "038/0014-D", "058/0051-D", "061/0017-D", "088/0050-D", "038/0015-D", "058/0054-D", "060/0008-D", "088/0054-D", "038/0016-D", 
        //                                       "058/0058-D", "058/0061-D", "088/0057-D", "058/0062-D", "088/0060-D", "038/0018-D", "058/0068-D", "060/0010-D", "088/0064-D", "038/0019-D", 
        //                                       "058/0072-D", "038/0020-D", "088/0070-D", "038/0021-D", "058/0080-D", "061/0026-D", "088/0074-D", "038/0022-D", "058/0084-D", "088/0077-D", 
        //                                       "038/0023-D", "058/0087-D", "088/0080-D", "038/0024-D", "058/0092-D", "060/0014-D", "088/0084-D", "038/0025-D", "058/0095-D", "058/0099-D", 
        //                                       "061/0030-D" };
        //string CargoSolicita = "ENCARGADO DEL ALMACEN GENERAL";
        //string Solicita = " L.C. LUIS FERNANDO SANCHEZ CERVANTES";

        //string CargoValida = "JEFA DE LA OFICINA DE ABASTECIMIENTO";
        //string Valida = "L.C. LUCÌA GABRIELA HERNÀNDEZ DE JESUS";

        //string CargoAutoriza = "DELEGADO ADMINISTRATIVO";
        //string Autoriza = "C.P. ALEJO CABRERA CRUZ";

        //string CargoVoBo = "SUBDELEGADA DE RECUROS MATERIALES Y SERVICIOS GENERALES";
        //string VoBo = "L.C. LAURA JÀCOME SANTAMARÌA";
        //bool quitarParteJustificacion = true;
        /************************************/

        ////CUARTO GRUPO: ====>REALIZADA (13/10/15)
        //string[] listadoFoliosAModificar = { "088/0087-D", "038/0026-D", "058/0100-D", "060/0015-D", "088/0090-D", "038/0027-D", "058/0103-D", "060/0016-D", "061/0032-D" };
        //string CargoSolicita = "ENCARGADO DEL ALMACEN GENERAL";
        //string Solicita = " L.C. LUIS FERNANDO SANCHEZ CERVANTES";

        //string CargoValida = "JEFA DE LA OFICINA DE ABASTECIMIENTO";
        //string Valida = "L.C. LUCÌA GABRIELA HERNÀNDEZ DE JESUS";

        //string CargoAutoriza = "DELEGADA ADMINISTRATIVA";
        //string Autoriza = "L.C. LAURA JÀCOME SANTAMARÌA";

        //string CargoVoBo = "SUBDELEGADA DE RECUROS MATERIALES Y SERVICIOS GENERALES";
        //string VoBo = "";
        //bool quitarParteJustificacion = true;
        ///************************************/

        //////QUINTO GRUPO: ====>REALIZADA (13/10/15)
        //string[] listadoFoliosAModificar = { "069/0014-D", "072/0015-D", "073/0014-D", "099/0014-D", "070/0014-D", "086/0043-D", "069/0015-D", "072/0016-D", "073/0015-D", "099/0015-D", 
        //                                       "070/0015-D", "086/0046-D", "069/0016-D", "072/0017-D", "073/0016-D", "099/0016-D", "070/0016-D", "086/0050-D", "069/0017-D", "072/0018-D", 
        //                                       "073/0017-D", "099/0017-D", "070/0017-D", "086/0053-D", "069/0018-D", "072/0019-D", "073/0018-D", "099/0018-D", "070/0018-D", "086/0056-D", 
        //                                       "069/0019-D", "072/0020-D", "073/0019-D", "099/0019-D", "070/0019-D", "086/0059-D", "069/0020-D", "072/0021-D", "073/0020-D", "069/0020-D", 
        //                                       "099/0020-D", "070/0020-D", "072/0022-D", "073/0021-D", "069/0021-D", "099/0021-D", "070/0021-D", "086/0067-D", "072/0023-D", "073/0022-D", 
        //                                       "069/0022-D", "099/0022-D", "070/0022-D", "086/0070-D", "072/0024-D", "073/0023-D", "069/0023-D", "099/0023-D", "070/0023-D", "086/0073-D", 
        //                                       "072/0025-D", "073/0024-D", "069/0024-D", "099/0024-D", "070/0024-D", "086/0076-D", "072/0026-D", "073/0025-D", "069/0025-D", "070/0025-D", 
        //                                       "086/0079-D" };
        //string CargoSolicita = "ENLACE ADMINISTRATIVO";
        //string Solicita = "L.A.E. FRANCISCO ARTURO CÀRDENAS CORTÈS";

        //string CargoValida = "JEFA DE LA OFICINA DE ABASTECIMIENTO";
        //string Valida = "L.C. LUCÌA GABRIELA HERNÀNDEZ DE JESUS";

        //string CargoAutoriza = "DELEGADO ADMINISTRATIVO";
        //string Autoriza = "C.P. ALEJO CABRERA CRUZ";

        //string CargoVoBo = "SUBDELEGADA DE RECUROS MATERIALES Y SERVICIOS GENERALES";
        //string VoBo = "L.C. LAURA JÀCOME SANTAMARÌA";
        //bool quitarParteJustificacion = true;
        /************************************/

        ////SEXTO GRUPO: ====>REALIZADA (13/10/15)
        //string[] listadoFoliosAModificar = { "072/0027-D", "073/0026-D", "069/0026-D", "070/0026-D", "086/0082-D", "072/0028-D", "073/0027-D", "069/0027-D", "086/0085-D" };
        //string CargoSolicita = "ENLACE ADMINISTRATIVO";
        //string Solicita = "L.A.E. FRANCISCO ARTURO CÀRDENAS CORTÈS";

        //string CargoValida = "JEFA DE LA OFICINA DE ABASTECIMIENTO";
        //string Valida = "L.C. LUCÌA GABRIELA HERNÀNDEZ DE JESUS";

        //string CargoAutoriza = "DELEGADA ADMINISTRATIVA";
        //string Autoriza = "L.C. LAURA JÀCOME SANTAMARÌA";

        //string CargoVoBo = "SUBDELEGADA DE RECUROS MATERIALES Y SERVICIOS GENERALES";
        //string VoBo = "";
        //bool quitarParteJustificacion = true;

        /************************************/

        //////PETICIÓN DE LA DGPRS: ====>REALIZADA (27/10/15)
        //string[] listadoFoliosAModificar = { "076/0024", "076/0027", "076/0029", "076/0033", "076/0014", "076/0016", "076/0020" };
        //string CargoSolicita = "JEFA DE LA OFICINA DE RECURSOS MATERIALES CON LA D.G.P.R.S.";
        //string Solicita = "LIC. GABRIELA SARAY SÁNCHEZ REYES";

        //string CargoValida = "IGUAL";//Valida o revisa
        //string Valida = "IGUAL";

        //string CargoAutoriza = "DELEGADA ADMINISTRATIVA CON LA D.G.P.R.S.";
        //string Autoriza = "L.A.E. SILVIA ABURTO MARÍN";

        //string CargoVoBo = "IGUAL";
        //string VoBo = "IGUAL";
        //bool quitarParteJustificacion = false;
        //string justificacionNueva = "PARA PROPORCIONAR ALIMENTACIÓN A INTERNOS QUE SE ENCUENTRAN EN EL MÓDULO PREVENTIVO 72 HORAS, EN LA CIUDAD DE VERACRUZ.";

        ////PETICIÓN DE LA DGPRS: ====>REALIZADA (27/10/15)
        //string[] listadoFoliosAModificar = { "076/0014-D", "076/0016-D", "076/0020-D", "076/0024-D", "076/0027-D", "076/0029-D" };
        //string CargoSolicita = "JEFA DE LA OFICINA DE RECURSOS MATERIALES CON LA D.G.P.R.S.";
        //string Solicita = "LIC. GABRIELA SARAY SÁNCHEZ REYES";

        //string CargoValida = "IGUAL";//Valida o revisa
        //string Valida = "IGUAL";

        //string CargoAutoriza = "DELEGADA ADMINISTRATIVA CON LA D.G.P.R.S.";
        //string Autoriza = "L.A.E. SILVIA ABURTO MARÍN";

        //string CargoVoBo = "IGUAL";
        //string VoBo = "IGUAL";
        //bool quitarParteJustificacion = false;
        //string justificacionNueva = "PARA PROPORCIONAR ALIMENTACIÓN A INTERNOS QUE SE ENCUENTRAN EN EL MÓDULO PREVENTIVO 72 HORAS, EN LA CIUDAD DE VERACRUZ.";


        //03/11/15
        //Para no cambiar nada, ingresar la cadena 'IGUAL', de lo contrario, si se deja en blanco, se borrará el contenido en la solicitud
        string[] listadoFoliosAModificar = { };
        string CargoSolicita = "IGUAL";
        string Solicita = "IGUAL";

        string CargoValida = "IGUAL";
        string Valida = "IGUAL";

        string CargoAutoriza = "IGUAL";
        string Autoriza = "IGUAL";

        string CargoVoBo = "IGUAL";
        string VoBo = "IGUAL";
        bool quitarParteJustificacion = true;
        string justificacionNueva = "IGUAL";

        ////PLANTILLA
        ////Para no cambiar nada, ingresar la cadena 'IGUAL', de lo contrario, si se deja en blanco, se borrará el contenido en la solicitud
        //string[] listadoFoliosAModificar = {};
        //string CargoSolicita = "IGUAL";
        //string Solicita = "IGUAL";

        //string CargoValida = "IGUAL";
        //string Valida = "IGUAL";

        //string CargoAutoriza = "IGUAL";
        //string Autoriza = "IGUAL";

        //string CargoVoBo = "IGUAL";
        //string VoBo = "IGUAL";
        //bool quitarParteJustificacion = true;
        //string justificacionNueva = "IGUAL";


        protected void Page_Load(object sender, EventArgs e)
        {

        }
        //MÉTODO PARA MODIFICAR LAS FIRMAS DE FORMA MÁS EFICIENTE
        protected void aplicarModificacionDeFirmas()
        {
            int numSolRequeridas = listadoFoliosAModificar.Count();
            int numSolModificadas = 0;
            alimentacionEntities ctx = new alimentacionEntities();
            txtResultado.Text = "SOLICITUDES NO MODIFICADAS:";
            foreach (string folio in listadoFoliosAModificar)
            {
                solicitud_articulos solicitud = ctx.solicitud_articulos.Where(s => s.folio.Equals(folio)).FirstOrDefault();
                string resultadoArticulo = "";
                if (solicitud != null)
                {
                    if (!Solicita.Equals("IGUAL"))
                    {
                        solicitud.solicita = Solicita;
                        solicitud.cargoOrgSolicita = CargoSolicita;
                    }
                    if (!Valida.Equals("IGUAL"))
                    {
                        solicitud.reviso = Valida;
                        solicitud.cargoOrgRevisa = CargoValida;
                    }
                    if (!Autoriza.Equals("IGUAL"))
                    {
                        solicitud.autorizo = Autoriza;
                        solicitud.cargoOrgAutoriza = CargoAutoriza;
                    }
                    if (!VoBo.Equals("IGUAL"))
                    {
                        solicitud.vobo = VoBo;
                        solicitud.cargoOrgVoBo = CargoVoBo;
                    }
                    if (quitarParteJustificacion)
                    {
                        string observacion = solicitud.observaciones;
                        string nuevaObserv = "";
                        string temp = "";
                        int index = observacion.ToUpper().IndexOf(parteDeObservaciones);
                        if (observacion.ToUpper().IndexOf(parteDeObservaciones) >= 0)
                        {
                            temp = observacion.Substring(0, index);
                            nuevaObserv = temp.Split('(')[0];
                        }
                        if (!String.IsNullOrEmpty(nuevaObserv))
                        {
                            solicitud.observaciones = nuevaObserv;
                        }
                    }
                    if (!justificacionNueva.Equals("IGUAL"))
                    {
                        solicitud.observaciones = justificacionNueva;
                    }
                    numSolModificadas++;
                    ctx.SaveChanges();
                }
                else
                {
                    txtResultado.Text += folio + ",";
                }
            }
            txtResultado.Text += "<br />" + "TOTAL REQUERIDAS:" + numSolRequeridas + " | " + "TOTAL MODIFICADAS:" + numSolModificadas;
        }

        protected void btnDisminuir_Click(object sender, EventArgs e)
        {
            aplicarModificacionDeFirmas();
        }
    }
}