using Microsoft.Win32.SafeHandles;
using System.Runtime.InteropServices;
using System.Text;
using static ApiComandero.Models.Comandas;

namespace ApiComandero
{
    public class Imprimir
    {


        [DllImport("kernel32.dll", SetLastError = true)]
        static extern SafeFileHandle CreateFile(string lpFileName, FileAccess dwDesiredAccess,
                      uint dwShareMode, IntPtr lpSecurityAttributes, FileMode dwCreationDisposition,
                                 FileAttributes dwFlagsAndAttributes, IntPtr hTemplateFile);
        public static void ImprimirMensaje(string impresora, string? descSector, string? descripcion, int nroMesa, string? nombre)
        {

            string? iP = "//SERVIDOR/COCINA";
            int cantSaltos = 0;
            int cantSaltosCut = 0;
            int margen = 0;
            string margin = "5";
            int anchoHoja = 50;



            if (iP != null && iP != "")
            {
                SafeFileHandle fileHandle = CreateFile(iP, FileAccess.Write, 0, IntPtr.Zero, FileMode.OpenOrCreate, 0, IntPtr.Zero);
                if (fileHandle.IsInvalid)                {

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

            // Tomo los Parametros de comandas
            string sPar = "1:1:0:xxxx:xxxx:xxxx";
            string[] sP = sPar.Split(":");
            int idImpComandaCentral = Convert.ToInt32(sP[0]);
            int detallarPlatos = Convert.ToInt32(sP[1]);
            int concatenarGustos = Convert.ToInt32(sP[2]);
            string? Delim1 = sP[3];
            string? Delim2 = sP[4];
            string? Delim3 = sP[5];

            // Obtengo un Array con los sectores y sus impresoras
            string[] sExp = { "1:Cocina:1:1://SERVIDOR/COCINA:7:7:5:50", "2:Barra:1:2://SERVIDOR/COCINA:7:7:5:50" };
            string se = "";
            for (int i = 0; i < sExp.Length; i++)
            {

                // Obtengo todos los sectores los recorro y los aplico al filtro
                string[] sE = sExp[i].Split(":");
                int idSectorExped = Convert.ToInt32(sE[0]);
                string descSector = sE[1];
                int combinaComandas = Convert.ToInt32(sE[2]);
                int idImpresora = Convert.ToInt32(sE[3]);
                string iP = sE[4];
                int cantSaltos = Convert.ToInt32(sE[5]);
                int cantSaltosCut = Convert.ToInt32(sE[6]);
                int margen = Convert.ToInt32(sE[7]);
                int anchoHoja = Convert.ToInt32(sE[8]);
                string margin = new string(' ', margen);
            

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
                int idSectorExped = Convert.ToInt32(sE[0]);
                string descSector = sE[1];
                int combinaComandas = Convert.ToInt32(sE[2]);
                int idImpresora = Convert.ToInt32(sE[3]);
                string iP = sE[4];
                int cantSaltos = Convert.ToInt32(sE[5]);
                int cantSaltosCut = Convert.ToInt32(sE[6]);
                int margen = Convert.ToInt32(sE[7]);
                int anchoHoja = Convert.ToInt32(sE[8]);
                string margin = new string(' ', margen);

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
