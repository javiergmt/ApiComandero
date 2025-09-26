using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.Win32.SafeHandles;
using System.Globalization;
using System.Runtime.InteropServices;
using System.Text;
using static ApiComandero.Models.ModelComandas;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace ApiComandero
{
    public class Imprimir
    {

        [DllImport("kernel32.dll", SetLastError = true)]
        static extern SafeFileHandle CreateFile(string lpFileName, FileAccess dwDesiredAccess,
                      uint dwShareMode, IntPtr lpSecurityAttributes, FileMode dwCreationDisposition,
                                 FileAttributes dwFlagsAndAttributes, IntPtr hTemplateFile);
        public static void ImprimirPrueba(string descripcion, string iP, int cantSaltos, int margen, int anchoHoja, int cantSaltosCut)
        {
            string margin = new string(' ', margen);
            SafeFileHandle fileHandle = CreateFile(iP, FileAccess.Write, 0, IntPtr.Zero, FileMode.OpenOrCreate, 0, IntPtr.Zero);
            if (fileHandle.IsInvalid)
            {
                throw new System.ComponentModel.Win32Exception(Marshal.GetLastWin32Error());
            }
            using (FileStream fs = new(fileHandle, FileAccess.Write))
            {
                Inicializar(fs);
                Letra_Normal_Normal(fs);
                ImprimirTexto(fs, margin + "######################################################");
                Letra_Doble_Alto(fs);
                ImprimirTexto(fs, margin + "                 PRUEBA DE COMANDERA");
                Letra_Normal_Normal(fs);
                ImprimirTexto(fs, margin + "######################################################");
                ImprimirTexto(fs, margin);
                ImprimirTexto(fs, margin + descripcion);
                Letra_Doble_Alto(fs);
                ImprimirTexto(fs, margin);
                ImprimirTexto(fs, margin + descripcion);
                ImprimirTexto(fs, margin);
                Letra_Normal_Normal(fs);
                ImprimirTexto(fs, margin + "######################################################");
                Letra_Doble_Alto(fs);
                ImprimirTexto(fs, margin + "               FIN PUREBA");
                Letra_Normal_Normal(fs);
                ImprimirTexto(fs, margin + "######################################################");
                SaltarLinea(fs, cantSaltosCut.ToString());
                Corte_Papel(fs);
                fs.Dispose();
            }
        
        }
        public static void ImprimirMensaje(string descripcion, string nombre, int nroMesa, int idSectorExped) 
        {
            string descSector="";
            string iP = "";
            string margin = "";
            int cantSaltosCut = 0;
            
            try
            {
                // Lee las lineas del archivo paramImpre.ini
                string filePath = Path.Combine(Directory.GetCurrentDirectory(), "paramSectores.ini");
                string[] sExp = File.ReadAllLines(filePath);

                for (int i = 0; i < sExp.Length; i++)
                {

                    // Obtengo todos los sectores los recorro y los aplico al filtro
                    string[] sE = sExp[i].Split(":");
                    if (idSectorExped == Convert.ToInt32(sE[0]))
                    {
                        descSector = sE[1];
                        iP = sE[4];
                        cantSaltosCut = Convert.ToInt32(sE[6]);
                        int margen = Convert.ToInt32(sE[7]);
                        margin = new string(' ', margen);
                        break;
                    }
                }
        
            }
            catch (Exception e)
            {
                Console.WriteLine("El archivo no pudo ser leído:");
                Console.WriteLine(e.Message);
               
            }

            if (iP != null && iP != "")
            {
                SafeFileHandle fileHandle = CreateFile(iP, FileAccess.Write, 0, IntPtr.Zero, FileMode.OpenOrCreate, 0, IntPtr.Zero);
                if (fileHandle.IsInvalid)
                {

                    throw new System.ComponentModel.Win32Exception(Marshal.GetLastWin32Error());
                }
                using (FileStream fs = new(fileHandle, FileAccess.Write))
                {
                    Inicializar(fs);

                    Letra_Normal_Normal(fs);
                    ImprimirTexto(fs, margin + "######################################################");
                    Letra_Doble_Alto(fs);
                    ImprimirTexto(fs, margin + "                 MENSAJE");
                    Letra_Normal_Normal(fs);
                    ImprimirTexto(fs, margin + "######################################################");
                    ImprimirTexto(fs, margin + "Sector: " + descSector);
                    ImprimirTexto(fs, margin + nombre);
                    ImprimirTexto(fs, margin + "Fecha:  " + DateTime.Now);
                    ImprimirTexto(fs, margin + "--------------------------------------------------");
                    Letra_Doble_Alto(fs);
                    ImprimirTexto(fs, margin + "Mesa " + nroMesa.ToString());
                    ImprimirTexto(fs, margin + descripcion);
                    ImprimirTexto(fs, margin);
                    Letra_Normal_Normal(fs);
                    ImprimirTexto(fs, margin + "######################################################");
                    Letra_Doble_Alto(fs);
                    ImprimirTexto(fs, margin + "               FIN MENSAJE");
                    Letra_Normal_Normal(fs);
                    ImprimirTexto(fs, margin + "######################################################");
                    SaltarLinea(fs, cantSaltosCut.ToString());
                    Corte_Papel(fs);
                    fs.Dispose();
                }
            }

        }

        public static void ImprimirComanda(comanda? c)
        {

            if (c == null)
            {     
                return;
            }

            int idImpComandaCentral = 0;
            int detallarPlatos = 0;
            int concatenarGustos = 0;
            string? Delim1 = "";
            string? Delim2 = "";
            string? Delim3 = "";
            try
            {
                // Lee las lineas del archivo paramImpre.ini
                string filePath = Path.Combine(Directory.GetCurrentDirectory(), "paramSectores.ini");
                string[] sPar = File.ReadAllLines(filePath);
                string[] sP = sPar[0].Split(":");
                idImpComandaCentral = Convert.ToInt32(sPar[0]);
                detallarPlatos = Convert.ToInt32(sP[1]);
                concatenarGustos = Convert.ToInt32(sP[2]);
                Delim1 = sP[3];
                Delim2 = sP[4];
                Delim3 = sP[5];
            }
            catch (Exception e)
            {
                Console.WriteLine("El archivo no pudo ser leído:");
                Console.WriteLine(e.Message);
            }

            int idSectorExped = 0;
            string descSector = "";
            int combinaComandas = 0;
            int idImpresora = 0;
            string iP = "";
            int cantSaltos = 0;
            int cantSaltosCut = 0;
            int margen = 0;
            int anchoHoja = 0;
            string margin = "";
            string[] sExp = [];
            try
            {
                // Lee las lineas del archivo paramImpre.ini
                string filePath = Path.Combine(Directory.GetCurrentDirectory(), "paramSectores.ini");
                sExp = File.ReadAllLines(filePath);

            }
            catch (Exception e)
            {
                Console.WriteLine("El archivo no pudo ser leído:");
                Console.WriteLine(e.Message);

            }
            for (int i = 0; i<sExp.Length; i++)
            {

                // Obtengo todos los sectores los recorro y los aplico al filtro
                string[] sE = sExp[i].Split(":");
                idSectorExped = Convert.ToInt32(sE[0]);
                descSector = sE[1];
                combinaComandas = Convert.ToInt32(sE[2]);
                idImpresora = Convert.ToInt32(sE[3]);
                iP = sE[4];
                cantSaltos = Convert.ToInt32(sE[5]);
                cantSaltosCut = Convert.ToInt32(sE[6]);
                margen = Convert.ToInt32(sE[7]);
                anchoHoja = Convert.ToInt32(sE[8]);
                margin = new string (' ', margen);

                #region Linq Deffered Query  
                var entradas = from p in c.platos
                               where (p.idSectorExped == idSectorExped && p.esEntrada)
                               select p;
                #endregion

                #region Linq Deffered Query  
                var detalle = from p in c.platos
                              where (p.idSectorExped == idSectorExped && !p.esEntrada)
                              select p;
                #endregion

                if (detalle.Count() > 0 || entradas.Count() > 0)
                {

                    var titulo = false;
                    var hayEntradas = entradas.Count() > 0;
                    if (iP != null && iP != "")
                    {
                        SafeFileHandle fileHandle = CreateFile(iP, FileAccess.Write, 0, IntPtr.Zero, FileMode.OpenOrCreate, 0, IntPtr.Zero);
                        if (fileHandle.IsInvalid)
                        {
                            throw new System.ComponentModel.Win32Exception(Marshal.GetLastWin32Error());
                        }
                        using (FileStream fs = new(fileHandle, FileAccess.Write))
                        {
                           

                            // Recorro las entradas
                            
                            foreach (var ent in entradas)
                            {
                                if (!titulo)
                                {
                                    titulo = true;
                                    Inicializar(fs);
                                    ImprimirTitulo(fs, margin, descSector, c.nroMesa.ToString(),
                                                   c.idMozo.ToString(), c.nombreMozo, c.comensales, c.fechaHora);

                                }
                                if (ent.idTipoConsumo == "CB")
                                {
                                    ImprimirTexto(fs, margin + ent.cant.ToString() + " EN COMBO: " + ent.descripcion + ' ' + ent.tamanio);
                                }
                                else
                                {
                                    ImprimirTexto(fs, margin + ent.cant.ToString() + ' ' + ent.descripcion);
                                    if (ent.tamanio != "")
                                    {
                                        ImprimirTexto(fs, margin + "   " + ent.tamanio);
                                    }
                                }

                                if (ent.obs != null && ent.obs != "")
                                {
                                    ImprimirTexto(fs, margin + "   " + ent.obs);
                                }

                                if (ent.gustos != null)
                                {
                                    foreach (var gusto in ent.gustos)
                                    {
                                        ImprimirTexto(fs, margin + "   " + gusto.descripcion);
                                    }
                                }
                            }
                            
                            if (hayEntradas)
                            {
                                Letra_Normal_Normal(fs);
                                ImprimirTexto(fs, margin + Delim1);
                                ImprimirTexto(fs, margin + Delim2);
                                ImprimirTexto(fs, margin + Delim3);
                                Letra_Doble_Alto(fs);
                            }

                            // Recorro el detalle
                            foreach (var det in detalle)
                            {
                                if (!titulo)
                                {
                                    titulo = true;
                                    Inicializar(fs);
                                    ImprimirTitulo(fs, margin, descSector, c.nroMesa.ToString(),
                                                   c.idMozo.ToString(), c.nombreMozo, c.comensales, c.fechaHora);

                                }
                                if (det.idTipoConsumo == "CB")
                                {
                                    ImprimirTexto(fs, margin + det.cant.ToString() + " EN COMBO: " + det.descripcion + ' ' + det.tamanio);
                                }
                                else
                                {
                                    ImprimirTexto(fs, margin + det.cant.ToString() + ' ' + det.descripcion);
                                    if (det.tamanio != "")
                                    {
                                        ImprimirTexto(fs, margin + "   " + det.tamanio);
                                    }
                                }
                                if (det.obs != null && det.obs != "")
                                {
                                    ImprimirTexto(fs, margin + "   " + det.obs);
                                }

                                if (det.gustos != null)
                                {
                                    foreach (var gusto in det.gustos)
                                    {
                                        ImprimirTexto(fs, margin + "   " + gusto.descripcion);
                                    }
                                }
                            }
                            if (titulo)
                            {
                                Letra_Normal_Normal(fs);
                                ImprimirTexto(fs, margin + "--------------------------------------------------");


                                // Impresion de Combinaciones para el sector idSectorExped
                                // Busco los platos de otros sectores que tienen Combinacion y son distintos a idSectorExped
                               
                                if (combinaComandas == 1)
                                {

                                    #region Linq Deffered Query  
                                    var combina = from cb in c.platos
                                                  where ((cb.idSectorExped != idSectorExped) && (cb.idSectorExped != 0))
                                                  select cb;
                                    #endregion
                                    string[] sectComb = [];
                                    List<string> platosComb = [];
                                    if (combina != null)
                                    {
                                        foreach (var comb in combina)
                                        {
                                            if (comb != null)
                                            {

                                                var sect = comb.idSectorExped;

                                                if (combinaComandas == 1)
                                                {
                                                    var descripcion = descSector;
                                                    int indice = Array.IndexOf(sectComb, descripcion);
                                                    if (indice == -1)
                                                    {
                                                        Array.Resize(ref sectComb, sectComb.Length + 1);
                                                        sectComb[sectComb.Length - 1] = descripcion;
                                                    }
                                                    platosComb.Add(comb.descripcion);

                                                }
                                             

                                            }
                                        }
                                        ;

                                        for (int j = 0; j < sectComb.Length; j++)
                                        {
                                            Letra_Normal_Normal(fs);
                                            ImprimirTexto(fs, margin + "Combina con: " + sectComb[j]);
                                        }

                                        if (detallarPlatos == 1)
                                        {
                                            string platosconcat = "";
                                            for (int k = 0; k < platosComb.Count; k++)
                                            {
                                                Letra_Normal_Normal(fs);
                                                if (concatenarGustos == 1)
                                                {
                                                    platosconcat = platosconcat + platosComb[k] + ",";
                                                }
                                                else
                                                {
                                                    ImprimirTexto(fs, margin + platosComb[k]);
                                                }

                                            }
                                            if (concatenarGustos == 1)
                                            {
                                                ImprimirTexto(fs, margin + platosconcat);
                                            }
                                        }

                                    }

                                }
                                
                                SaltarLinea(fs, "1");
                                Letra_Normal_Normal(fs);
                                ImprimirTexto(fs, margin + "     " + "####################### FIN ####################");
                                SaltarLinea(fs, cantSaltosCut.ToString());
                                Corte_Papel(fs);
                            }
                            
                            fs.Dispose();

                        } // FIN DEL USING

                    } // Fin del if de impresora
                } // fin del if de impresora
            } // Fin del While

      

            // Comanda Centralizada
          
            if (idImpComandaCentral != 0)
            {
                int ni = -1;
                // Busco la impresora central
                for (int i = 0; i < sExp.Length; i++)
                {
                    string[] sEb = sExp[i].Split(":");
                    
                    if (idImpComandaCentral == Convert.ToInt32(sEb[3])) {
                        ni = i;
                        break;
                    }
                }
                string[] sE = sExp[ni].Split(":");
                idSectorExped = Convert.ToInt32(sE[0]);
                descSector = sE[1];
                combinaComandas = Convert.ToInt32(sE[2]);
                idImpresora = Convert.ToInt32(sE[3]);
                iP = sE[4];
                cantSaltos = Convert.ToInt32(sE[5]);
                cantSaltosCut = Convert.ToInt32(sE[6]);
                margen = Convert.ToInt32(sE[7]);
                anchoHoja = Convert.ToInt32(sE[8]);
                margin = new string(' ', margen);

                if (iP != null && iP != "")
                {
                    SafeFileHandle fileHandle = CreateFile(iP, FileAccess.Write, 0, IntPtr.Zero, FileMode.OpenOrCreate, 0, IntPtr.Zero);
                    if (fileHandle.IsInvalid)
                    {
                 
                        throw new System.ComponentModel.Win32Exception(Marshal.GetLastWin32Error());
                    }

                    using (FileStream fs = new(fileHandle, FileAccess.Write))
                    {
                        Inicializar(fs);
                        var titulo = false;

                        for (int j = 0; j < sExp.Length; j++)
                        {
                            string[] sEc = sExp[j].Split(":");
                            int idSectorExpedCent = Convert.ToInt32(sEc[0]);
                            string descSectorCent = sEc[1];

                            #region Linq Deffered Query  
                            var centralizada = from md in c.platos
                                               where (md.idSectorExped == idSectorExpedCent)
                                               select md;
                            #endregion
                            bool titulosector = false;
                            foreach (var ct in centralizada)
                            {
                                if (!titulo)
                                {
                                    titulo = true;

                                    Inicializar(fs);
                                    ImprimirTitulo(fs, margin, "", c.nroMesa.ToString(),
                                                    c.idMozo.ToString(), c.nombreMozo, c.comensales, c.fechaHora);
                                    SaltarLinea(fs, "1");
                                    Letra_Normal_Normal(fs);
                                }



                                if (!titulosector)
                                {
                                    titulosector = true;
                                    SaltarLinea(fs, "1");
                                    Letra_Normal_Normal(fs);
                                    ImprimirTexto(fs, margin + "--------------------------------------------------");
                                    Letra_Doble_Alto(fs);
                                    ImprimirTexto(fs, margin + "          " + "Sector: " + descSectorCent);
                                    Letra_Normal_Normal(fs);
                                    ImprimirTexto(fs, margin + "--------------------------------------------------");

                                }
                                Letra_Doble_Alto(fs);
                                if (ct.impCentralizada == 1)
                                {
                                    if (ct.idTipoConsumo == "CB")
                                    {
                                        ImprimirTexto(fs, margin + ct.cant.ToString() + " EN COMBO: " + ct.descripcion + ' ' + ct.tamanio);
                                    }
                                    else
                                    {
                                        ImprimirTexto(fs, margin + ct.cant.ToString() + ' ' + ct.descripcion);
                                        if (ct.tamanio != "")
                                        {
                                            ImprimirTexto(fs, margin + "   " + ct.tamanio);
                                        }
                                    }

                                    if (ct.obs != null && ct.obs != "")
                                    {
                                        ImprimirTexto(fs, margin + "   " + ct.obs);
                                    }

                                    if (ct.gustos != null)
                                    {
                                        foreach (var gusto in ct.gustos)
                                        {
                                            ImprimirTexto(fs, margin + "   " + gusto.descripcion);
                                        }
                                    }
                                }

                            } // fin del foreach de centralizada
                        } // fin del while de sectores
                        if (titulo)
                        {
                            Letra_Normal_Normal(fs);
                            ImprimirTexto(fs, margin + "--------------------------------------------------");
                            SaltarLinea(fs, "1");
                            ImprimirTexto(fs, margin + "     " + "####################### FIN ####################");
                            SaltarLinea(fs, cantSaltosCut.ToString());
                            Corte_Papel(fs);
                        }
                        fs.Dispose();

                    } // fin del using de fs
                }

            } // fin del if de impresora centralizada
   

        }

        public static void ImprimirAceptacion(MesaCerrarMozo? m, string? con)
        {
            if (m == null)
            {
                return;
            }
            int idSectorExped = 0;
            string descSector = "";
            int combinaComandas = 0;
            int idImpresora = 0;
            string iP = "";
            int cantSaltos = 0;
            int cantSaltosCut = 0;
            int margen = 0;
            int anchoHoja = 0;
            string margin = "";
            string[] sExp = [];
           
            CultureInfo culture = new("es-AR");
            NumberFormatInfo nfi = new CultureInfo("es-AR", false).NumberFormat;

            SqlConnection conPar = new(con);
            SqlDataReader dataParamCom;
            string sqlParamCom = "Select * From Parametros";
            conPar.Open();
            SqlCommand cmdParamCom = new SqlCommand(sqlParamCom, conPar);
            dataParamCom = cmdParamCom.ExecuteReader();
            dataParamCom.Read();
            string? Leyenda1 = dataParamCom["LeyendaAcep1"].ToString();
            string? Leyenda2 = dataParamCom["LeyendaAcep2"].ToString();
            string? Leyenda3 = dataParamCom["LeyendaAcep3"].ToString();
            string? Leyenda4 = dataParamCom["LeyendaAcep4"].ToString();
            string? LeyendaPie1 = dataParamCom["LeyendaPie1"].ToString();
            string? LeyendaPie2 = dataParamCom["LeyendaPie1"].ToString();
            string? LeyendaPie3 = dataParamCom["LeyendaPie1"].ToString();
            string? LeyendaPie4 = dataParamCom["LeyendaPie1"].ToString();
            decimal Propina = dataParamCom["Propina"] != DBNull.Value ? Convert.ToDecimal(dataParamCom["Propina"]) : 0;
            string? PropinaTxt = dataParamCom["PropinaLeyenda"].ToString();
            string? PropinaTxt2 = dataParamCom["PropinaLeyenda2"].ToString();
            bool? PropinaAliasMozo = (bool?)dataParamCom["PropinaAliasMozo"];
            decimal PorcDesc = dataParamCom["PorcDescPagoEfectivo"] != DBNull.Value ? Convert.ToDecimal(dataParamCom["PorcDescPagoEfectivo"]) : 0;
            int idImpresora = dataParamCom["idImpresoraTicket"] != DBNull.Value ? Convert.ToInt32(dataParamCom["idImpresoraTicket"]) : 0;

            int ni = -1;
            // Busco la impresora central
            for (int i = 0; i < sExp.Length; i++)
            {
                string[] sEb = sExp[i].Split(":");

                if (idImpresora == Convert.ToInt32(sEb[3]))
                {
                    ni = i;
                    break;
                }
            }
            string[] sE = sExp[ni].Split(":");
            idSectorExped = Convert.ToInt32(sE[0]);
            descSector = sE[1];
            combinaComandas = Convert.ToInt32(sE[2]);
            idImpresora = Convert.ToInt32(sE[3]);
            iP = sE[4];
            cantSaltos = Convert.ToInt32(sE[5]);
            cantSaltosCut = Convert.ToInt32(sE[6]);
            margen = Convert.ToInt32(sE[7]);
            anchoHoja = Convert.ToInt32(sE[8]);
            margin = new string(' ', margen);

            
            string? aliasMozo = "";

            if (iP != null && iP != "")
            {
                SafeFileHandle fileHandle = CreateFile(iP, FileAccess.Write, 0, IntPtr.Zero, FileMode.OpenOrCreate, 0, IntPtr.Zero);
                if (fileHandle.IsInvalid)
                {
     
                    throw new System.ComponentModel.Win32Exception(Marshal.GetLastWin32Error());
                }
                using (FileStream fs = new(fileHandle, FileAccess.Write))
                {
                    Inicializar(fs);
                    Letra_Normal_Normal(fs);

                    ImprimirCentrado(fs, margin, "<< Aceptacion de Consumo >>", 60);
                    if (Leyenda1 != "")
                    {
                        ImprimirCentrado(fs, margin, Leyenda1, 60);
                    }
                    if (Leyenda2 != "")
                    {
                        ImprimirCentrado(fs, margin, Leyenda2, 60);
                    }
                    if (Leyenda3 != "")
                    {
                        ImprimirCentrado(fs, margin, Leyenda3, 60);
                    }
                    if (Leyenda4 != "")
                    {
                        ImprimirCentrado(fs, margin, Leyenda4, 60);
                    }

                    decimal pagos = 0;
                    /*
                    SqlConnection conPag = new(con);
                    SqlDataReader dataPag;
                    // Pagos en mesa
                    string sqlPag = "select SUM( case when F.tipo = 'NC' then - F.Total else F.total end ) as Pagos " +
                    " from EN_MESA_PAGOS P " +
                    " INNER JOIN FACENC F ON(P.TipoComp = F.TIPO and P.NroComp = F.Nro) " +
                    " Where(P.NroMesa = " + m.nroMesa + ")";
                    conPag.Open();
                    SqlCommand cmdPag = new SqlCommand(sqlPag, conPag);
                    dataPag = cmdPag.ExecuteReader();
                    dataPag.Read();
                    try
                    {
                        pagos = Convert.ToDecimal(dataPag["Pagos"]);
                    }
                    catch (Exception e)
                    {
                        pagos = 0;
                    }

                    conPag.Close();
                    */
                    /*
                   
                    SqlConnection conDet = new(con);
                    SqlDataReader dataDetCon;
                    // Aca deberia hacer inner join con En_Mesa para obtener el nombre del mozo
                    string sqlDetCon = "Select R.*, M.Nombre,M.NroPager From (Select D.Cant, D.Descripcion, " +
                        "D.Importe, E.idMozo, E.Fecha, E.NroMesa From EN_MESADET D INNER JOIN EN_MESA E ON E.NroMesa = D.NroMesa " +
                        " Where D.NroMesa = " + m.nroMesa + ") R " +
                        "INNER JOIN MOZOS M ON M.idMozo = R.idMozo";

                    conDet.Open();
                    SqlCommand cmdDetCon = new SqlCommand(sqlDetCon, conDet);
                    dataDetCon = cmdDetCon.ExecuteReader();
                    */
                    bool titulo = true;
                    decimal total = 0;

                    //while (dataDetCon.Read())
                    //{
                        int cant = 1;
                        string? descripcion = "";
                        decimal importe = 10;
                        int idMozo = 1;
                        string? nombre = "mozo";
                        aliasMozo = "";
                        total += importe;

                        if (titulo)
                        {
                            titulo = false;
                            ImprimirTexto(fs, margin + "Fecha:  " + DateTime.Now);
                            Letra_Doble_Alto(fs);
                            ImprimirTexto(fs, margin + "Mesa: " + m.nroMesa.ToString());
                            ImprimirTexto(fs, margin + "Mozo: (" + idMozo.ToString() + ") " + nombre);
                            ImprimirTexto(fs, margin + "Cliente: CONSUMIDOR FINAL");
                            ImprimirTexto(fs, margin + "");
                            Letra_Normal_Normal(fs);
                            ImprimirTexto(fs, margin + "Cant Descripcion                          Importe ");
                            ImprimirTexto(fs, margin + "--------------------------------------------------");
                        }

                        ImprimirTexto(fs, margin + cant.ToString("0.00") + " " + descripcion);
                        ImprimirTexto(fs, margin + ".................................... $ " + EspaciosIzq(importe.ToString("#.00"), 10));

                    //}
                    ImprimirTexto(fs, margin + "--------------------------------------------------");
                    ImprimirTexto(fs, margin + "                           Subtotal: $ " + EspaciosIzq(total.ToString("#.00"), 10));
                    if (pagos != 0)
                    {
                        ImprimirTexto(fs, margin + "                              Pagos: $ " + EspaciosIzq(pagos.ToString("#.00"), 10));
                        total = total - pagos;
                    }
                    else
                    {
                        ImprimirTexto(fs, margin + "                            Descuento:       0.00");
                    }
                    Letra_Doble_Alto(fs);
                    ImprimirTexto(fs, margin + "                 TOTAL: $ " + EspaciosIzq(total.ToString("#.00"), 10));

                    if (PorcDesc != 0)
                    {
                        string porcDesc = EspaciosIzq(PorcDesc.ToString("#.00"), 10);
                        ImprimirTexto(fs, margin + "TOTAL PAGO EFVO: ( -" + porcDesc.Trim() + "%): $ " + EspaciosIzq((total - (total * PorcDesc / 100)).ToString("#.00").Trim(), 10));
                    }

                    if (Propina != 0)
                    {
                        ImprimirTexto(fs, margin + PropinaTxt + ' ' + EspaciosIzq(Propina.ToString("#.00"), 10).Trim() + " %");
                        ImprimirTexto(fs, margin + "TOTAL con Propina $ " + EspaciosIzq((total + (total * Propina / 100)).ToString("#.00").Trim(), 10));
                        if (PropinaTxt2 != "")
                        {
                            ImprimirTexto(fs, margin + PropinaTxt2);
                        }
                        if (PropinaAliasMozo == true)
                        {
                            ImprimirTexto(fs, margin + "Alias: " + aliasMozo);
                        }

                    }

                    Letra_Normal_Normal(fs);
                    ImprimirTexto(fs, margin + "");
                    if (LeyendaPie1 != "")
                    {
                        ImprimirCentrado(fs, margin, LeyendaPie1, 60);
                    }
                    if (LeyendaPie2 != "")
                    {
                        ImprimirCentrado(fs, margin, LeyendaPie2, 60);
                    }
                    if (LeyendaPie3 != "")
                    {
                        ImprimirCentrado(fs, margin, LeyendaPie3, 60);
                    }
                    if (LeyendaPie4 != "")
                    {
                        ImprimirCentrado(fs, margin, LeyendaPie4, 60);
                    }

                    SaltarLinea(fs, cantSaltosCut.ToString());
                    Corte_Papel(fs);
                    fs.Dispose();
                   
                }
              
            }
        }



        // =============================================================================================================================
        //                                                 Funciones de impresion
        // =============================================================================================================================
        public static void ImprimirTitulo(FileStream? fs, string? margin, string? sector, string? nroMesa,
            string? nroMozo, string? nombMozo, int comensales, DateTime fechaHora)

        {
            if (fs == null)
            {
                return;
            }
            Letra_Normal_Normal(fs);
            ImprimirTexto(fs, margin + "     " + "################### INICIO ###################");
            Letra_Doble_Alto(fs);
            if (sector != "")
            {
                ImprimirTexto(fs, margin + "          " + "Sector: " + sector);
            }
            ImprimirTexto(fs, "");
            ImprimirTexto(fs, margin + "Mesa: " + nroMesa);
            ImprimirTexto(fs, margin + "Mozo: (" + nroMozo + ") " + nombMozo);
            //ImprimirTexto(fs, margin + fechaHora.ToShortDateString() + ' ' + fechaHora.ToShortTimeString());
            ImprimirTexto(fs, margin + DateTime.Now);
            ImprimirTexto(fs, margin + "Comensales: " + comensales.ToString());
            Letra_Normal_Normal(fs);
            ImprimirTexto(fs, margin + "--------------------------------------------------");
            Letra_Doble_Alto(fs);
        }

        public static void Inicializar(FileStream fs)
        {
            fs.WriteByte(0x1b); // ESC
            fs.WriteByte(0x40); // @
        }

        public static void SaltarLinea(FileStream fs, string? n)
        {
            fs.WriteByte(0x1b); // ESC
            fs.WriteByte(Convert.ToByte('d')); // feed n lines
            fs.WriteByte(Convert.ToByte(n)); // n lines

        }

        public static void ImprimirTexto(FileStream fs, string? texto)
        {
            if (texto == null)
            {
                return;
            }
            fs.Write(Encoding.ASCII.GetBytes(texto), 0, texto.Length);
            fs.WriteByte(0x1b); // ESC
            fs.WriteByte(Convert.ToByte('d')); // feed n lines
            fs.WriteByte(Convert.ToByte(1)); // n lines

        }

        public static void ImprimirCentrado(FileStream fs, string? margin, string? cadena, int ancho)
        {

            int cantEspacios = 0;
            if (cadena != null)
            {
                cantEspacios = (int)(ancho - cadena.Length) / 2;

            }
            string espacios = string.Concat(System.Linq.Enumerable.Repeat(' ', (int)cantEspacios));
            ImprimirTexto(fs, margin + espacios + cadena);
        }

        public static string EspaciosIzq(string? cadena, int ancho)
        {
            int cantEspacios = 0;
            if (cadena != null)
            {
                cantEspacios = (int)(ancho - cadena.Length);

            }
            string espacios = string.Concat(System.Linq.Enumerable.Repeat(' ', (int)cantEspacios));
            return espacios + cadena;
        }

        public static void Letra_Normal_Normal(FileStream fs)
        {
            fs.WriteByte(0x1b); // ESC
            fs.WriteByte(Convert.ToByte(33)); //
            fs.WriteByte(Convert.ToByte(1)); // 

        }

        public static void Letra_Negrita(FileStream fs)
        {
            fs.WriteByte(0x1b); // ESC
            fs.WriteByte(Convert.ToByte(33)); // 
            fs.WriteByte(Convert.ToByte(8)); // 

        }

        public static void Letra_Doble_Alto(FileStream fs)
        {
            fs.WriteByte(0x1b); // ESC
            fs.WriteByte(Convert.ToByte(33));
            fs.WriteByte(Convert.ToByte(16));

        }

        public static void Letra_Doble_Ancho(FileStream fs)
        {
            fs.WriteByte(0x1b); // ESC
            fs.WriteByte(Convert.ToByte(33));
            fs.WriteByte(Convert.ToByte(32));

        }

        public static void Letra_Negrita_Doble_Ancho(FileStream fs)
        {
            fs.WriteByte(0x1b); // ESC
            fs.WriteByte(Convert.ToByte(33)); // 
            fs.WriteByte(Convert.ToByte(40)); // 

        }
        public static void Letra_Negrita_Doble_Alto(FileStream fs)
        {
            fs.WriteByte(0x1b); // ESC
            fs.WriteByte(Convert.ToByte(33)); // 
            fs.WriteByte(Convert.ToByte(24)); // 

        }
        public static void Corte_Papel(FileStream fs)
        {
            fs.WriteByte(0x1b); // ESC
            fs.WriteByte(Convert.ToByte(105)); // 

        }
    }

}
