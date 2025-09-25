using DGSG.Infraestructure.Model;
using DGSG.Infraestructure.ModelEF;
using System;
using System.Collections.Generic;
using System.Dynamic;
using System.Text;
using System.Linq;
using System.Globalization;
using System.ComponentModel.DataAnnotations;
using Remotion.Linq.Utilities;
using System.Transactions;
using System.Security.Cryptography;

namespace DGSG.Infraestructure.RepositoriesEF
{
    public interface IAdministradorServRepository
    {
        ExpandoObject GetInfoLuz();
        ExpandoObject GetInformacionTratada();
        ExpandoObject GetInformacionPotable();
        List<PagoAguaPotableEF> GetInfoPotableBasica();
        List<PagoAguasTratadas> GetInfoTratadaBasica();
        List<PagoLuz> GetInfoLuzBasica();
        string intaMes(int entero);
        int ActualizarLuz(PagoLuz pagoLuz);
        int ActualizarPotable(PagoAguaPotable pagoAguaPotable);
        int ActualizarTratada(PagoAguasTratadas pagoAguasTratadas);
        int InsertLuz(PagoLuz insertPagoLuz);
        int InsertPotable(string periodo, string inmueble, string monto, string observacion);     
        int InsertTratada(string mes, string inmueble, string monto);
    }

    public class AdministradorServRepository : IAdministradorServRepository
    {
        private readonly BD_HerramientasDGSGContext context;

        public AdministradorServRepository(BD_HerramientasDGSGContext context)
        {
            this.context = context;
        }

        public List<PagoAguasTratadas> GetInfoTratadaBasica()
        {
            var resultado = (from reg in context.PagoAguasTratadas
                             select new PagoAguasTratadas
                             {
                                 pkClave = reg.pkClave,
                                 fcInmueble = reg.fcInmueble,
                                 fcMonto=reg.fcMonto,
                                 fdFecha=reg.fdFecha
                             }).ToList();
            return resultado;
        }

        public int InsertTratada(string mes, string inmueble, string monto)
        {
            if (inmueble == null)
            {
                return 4;
            }
            int mess = mesaInt(mes);
            if (mess==0)
            {
                return 3;
            }

            DateTime fecha = DateTime.Parse("3/" + mess + "/2020");

            var pagoActivo = (from pago in context.PagoAguasTratadas
                              where pago.fcInmueble.Equals(inmueble) && pago.fdFecha.Equals(fecha)
                              select pago).FirstOrDefault();

            if (pagoActivo.fcMonto != "0")
            {
                return 2;
            }

            pagoActivo.fcMonto = monto;
            context.PagoAguasTratadas.Update(pagoActivo);
            context.SaveChanges();
            return 1;
        }

        public int InsertPotable(string periodo, string inmueble, string monto, string observacion)
        {
            {
                if (inmueble == null)
                {
                    return 4;
                }
                if (periodo == null)
                {
                    return 3;
                }

                var pagoActivo = (from pago in context.PagoAguaPotable
                                  where pago.fcInmueble.Equals(inmueble)
                                  && pago.fcPeriodo.Equals(periodo)
                                  && pago.fiAnio.Equals(2020)
                                  select pago).FirstOrDefault();

                if (pagoActivo.fiMonto != null)
                {
                    return 2;
                }
                


                pagoActivo.fiMonto = Convert.ToDouble(monto);
                pagoActivo.fcObservaciones = observacion;
                //context.PagoAguaPotable.Update(pagoActivo);
                //context.SaveChanges();
                return 1;
            }
        }

        public int InsertLuz(PagoLuz insertPagoLuz)
        {
            PagoLuz p = new PagoLuz();
            p.fcAnio = insertPagoLuz.fcAnio;
            p.fcDireccion = insertPagoLuz.fcDireccion;
            p.fcEstatus = insertPagoLuz.fcEstatus;
            p.fcMes = insertPagoLuz.fcMes;
            p.fcObservaciones = insertPagoLuz.fcObservaciones;
            p.fcPoblado = insertPagoLuz.fcPoblado;
            p.fdFechaAlta = insertPagoLuz.fdFechaAlta;
            p.fdFechaAtencionCFE = insertPagoLuz.fdFechaAtencionCFE;
            p.fdFechaBaja = insertPagoLuz.fdFechaBaja;
            p.fiCantidad = insertPagoLuz.fiCantidad;

            context.PagoLuz.Add(p);
            context.SaveChanges();

            return p.pkClave;
        }

        public int ActualizarTratada(PagoAguasTratadas pagoAguasTratadas)
        {
            var actpago = (from pago in context.PagoAguasTratadas
                           where pago.pkClave.Equals(pagoAguasTratadas.pkClave)
                           select pago).FirstOrDefault();

            actpago.fcInmueble = pagoAguasTratadas.fcInmueble;
            actpago.fcMonto = pagoAguasTratadas.fcMonto;
            actpago.fdFecha = pagoAguasTratadas.fdFecha;
            context.PagoAguasTratadas.Update(actpago);
            context.SaveChanges();
            return 1;
        }

        public int ActualizarPotable(PagoAguaPotable pagoAguaPotable)
        {
            var actpago = (from pago in context.PagoAguaPotable
                           where pago.pkClave.Equals(pagoAguaPotable.pkClave)
                           select pago).FirstOrDefault();

            actpago.fcInmueble = pagoAguaPotable.fcInmueble;
            actpago.fcObservaciones = pagoAguaPotable.fcObservaciones;
            actpago.fcPeriodo = pagoAguaPotable.fcPeriodo;
            actpago.fiAnio = pagoAguaPotable.fiAnio;
            actpago.fiMonto = pagoAguaPotable.fiMonto;
            context.PagoAguaPotable.Update(actpago);
            context.SaveChanges();
            return 1;
        }

        public int ActualizarLuz(PagoLuz pagoLuz)
        {
            var actpago = (from pago in context.PagoLuz
                           where pago.pkClave.Equals(pagoLuz.pkClave)
                           select pago).FirstOrDefault();

            actpago.fcAnio = pagoLuz.fcAnio;
            actpago.fcDireccion = pagoLuz.fcDireccion;
            actpago.fcEstatus = pagoLuz.fcEstatus;
            actpago.fcMes = pagoLuz.fcMes;
            actpago.fcObservaciones = pagoLuz.fcObservaciones;
            actpago.fcPoblado = pagoLuz.fcPoblado;
            actpago.fdFechaAlta = pagoLuz.fdFechaAlta;
            actpago.fdFechaAtencionCFE = pagoLuz.fdFechaAtencionCFE;
            actpago.fdFechaBaja = pagoLuz.fdFechaBaja;
            actpago.fiCantidad = pagoLuz.fiCantidad;
            context.PagoLuz.Update(actpago);
            context.SaveChanges();
            return 1;
        }

        public ExpandoObject GetInfoLuz()
        {
            var result = (from reg in context.PagoLuz
                          select new PagoLuz
                          {
                              pkClave = reg.pkClave,
                              fcAnio = reg.fcAnio,
                              fcDireccion = reg.fcDireccion,
                              fcEstatus = reg.fcEstatus,
                              fcMes = reg.fcMes,
                              fcObservaciones = reg.fcObservaciones,
                              fcPoblado = reg.fcPoblado,
                              fdFechaAlta = reg.fdFechaAlta,
                              fdFechaAtencionCFE = reg.fdFechaAtencionCFE,
                              fdFechaBaja = reg.fdFechaBaja,
                              fiCantidad = reg.fiCantidad
                          }).ToList();

            double totalPagado = 0;
            for (int i = 0; i < result.Count; i++)
            {
                if (result[i].fiCantidad == null)
                {
                    totalPagado = totalPagado + 0;
                }
                else
                    totalPagado = (double)(totalPagado + result[i].fiCantidad);
            }

            var pagadoMes = result
                .GroupBy(x => x.fcMes)
                .Select(x => new
                {
                    periodo = x.Key,
                    monto = MontoMensual(x.Key, result)
                }).ToList();

            var direccion = result
                .GroupBy(x => x.fcDireccion)
                .OrderBy(x => x.Count())
                .Select(x => x.Key).ToList();

            direccion.Sort();

            var poblado = result
                .GroupBy(x => x.fcPoblado)
                .OrderBy(x => x.Count())
                .Select(x => x.Key).ToList();

            poblado.Sort();

            var mes = result
                .GroupBy(x => x.fcMes)
                .OrderBy(x => x.Count())
                .Select(x => x.Key).ToList();

            dynamic tablas = new ExpandoObject();
            tablas.totalPagado = totalPagado;
            tablas.direccion = direccion;
            tablas.poblado = poblado;
            tablas.mes = mes;
            tablas.pagadoMes = pagadoMes;

            return tablas;
        }

        public List<PagoLuz> GetInfoLuzBasica()
        {
            var resultado=
            (from reg in context.PagoLuz
             select new PagoLuz
             {
                 pkClave = reg.pkClave,
                 fcAnio = reg.fcAnio,
                 fcDireccion = reg.fcDireccion,
                 fcEstatus = reg.fcEstatus,
                 fcMes = reg.fcMes,
                 fcObservaciones = reg.fcObservaciones,
                 fcPoblado = reg.fcPoblado,
                 fdFechaAlta = reg.fdFechaAlta,
                 fdFechaAtencionCFE = reg.fdFechaAtencionCFE,
                 fdFechaBaja = reg.fdFechaBaja,
                 fiCantidad = reg.fiCantidad
             }).ToList();
            return resultado;
        }

        public List<PagoAguaPotableEF> GetInfoPotableBasica()
        {
            var resultado = (from reg in context.PagoAguaPotable
                             select new PagoAguaPotableEF
                             {
                                 pkClave = reg.pkClave,
                                 fcInmueble = reg.fcInmueble,
                                 fcPeriodo = reg.fcPeriodo,
                                 fiAnio = reg.fiAnio,
                                 fiMonto = reg.fiMonto,
                                 fcObservaciones = reg.fcObservaciones,
                                 montoString = reg.fiMonto.ToString()
                             }).ToList();
            return resultado;
        }

        public ExpandoObject GetInformacionPotable()
        {
            var resultado = (from reg in context.PagoAguaPotable
                             select new PagoAguaPotable
                             {
                                 pkClave = reg.pkClave,
                                 fcInmueble = reg.fcInmueble,
                                 fcPeriodo = reg.fcPeriodo,
                                 fiAnio = reg.fiAnio,
                                 fiMonto = reg.fiMonto,
                                 fcObservaciones = reg.fcObservaciones,
                                 //montoString = reg.fiMonto.ToString().ToString()
        }).ToList();

            var pagado15 = MontoAnual(resultado.Where(x => x.fiAnio == 2015).Select(x => x.fiMonto).ToList());
            var pagado16 = MontoAnual(resultado.Where(x => x.fiAnio == 2016).Select(x => x.fiMonto).ToList());
            var pagado17 = MontoAnual(resultado.Where(x => x.fiAnio == 2017).Select(x => x.fiMonto).ToList());
            var pagado18 = MontoAnual(resultado.Where(x => x.fiAnio == 2018).Select(x => x.fiMonto).ToList());
            var pagado19 = MontoAnual(resultado.Where(x => x.fiAnio == 2019).Select(x => x.fiMonto).ToList());
            var pagado20 = MontoAnual(resultado.Where(x => x.fiAnio == 2020).Select(x => x.fiMonto).ToList());

            double totalPagado = 0;
            for (int i = 0; i < resultado.Count; i++)
            {
                if (resultado[i].fiMonto == null)
                {
                    totalPagado = totalPagado + 0;
                }
                else
                {
                    totalPagado = (double)(totalPagado + resultado[i].fiMonto);
                }
            }

            var pagos15 = resultado.Where(x => x.fiAnio == 2015).GroupBy(x => x.fcPeriodo)
                .Select(x => new
                {
                    periodo = x.Key,//El key es el periodo (1er bimestre etc.)
                    monto = MontoMensual(x.Key, resultado, 2015)
                }).ToList();

            var pagos16 = resultado.Where(x => x.fiAnio == 2016).GroupBy(x => x.fcPeriodo)
                .Select(x => new
                {
                    periodo = x.Key,//El key es el periodo (1er bimestre etc.)
                    monto = MontoMensual(x.Key, resultado, 2016)
                }).ToList();

            var pagos17 = resultado.Where(x => x.fiAnio == 2017).GroupBy(x => x.fcPeriodo)
                .Select(x => new
                {
                    periodo = x.Key,//El key es el periodo (1er bimestre etc.)
                    monto = MontoMensual(x.Key, resultado, 2017)
                }).ToList();

            var pagos18 = resultado.Where(x => x.fiAnio == 2018).GroupBy(x => x.fcPeriodo)
                .Select(x => new
                {
                    periodo = x.Key,//El key es el periodo (1er bimestre etc.)
                    monto = MontoMensual(x.Key, resultado, 2018)
                }).ToList();

            var pagos19 = resultado.Where(x => x.fiAnio == 2019).GroupBy(x => x.fcPeriodo)
                .Select(x => new
                {
                    periodo = x.Key,//El key es el periodo (1er bimestre etc.)
                    monto = MontoMensual(x.Key, resultado, 2019)
                }).ToList();

            var pagos20 = resultado.Where(x => x.fiAnio == 2020).GroupBy(x => x.fcPeriodo)
                .Select(x => new
                {
                    periodo = x.Key,//El key es el periodo (1er bimestre etc.)
                    monto = MontoMensual(x.Key, resultado, 2020)
                }).ToList();

            var porPrimaveraReforma80 = resultado.Where(x => x.fcInmueble == "Reforma 80")
                .GroupBy(x => x.fiAnio)
                .OrderBy(x => x.Count())
                .Select(x => new
                {
                    anio = x.Key.ToString(),
                    monto = MontoAnualInt(resultado.Where(z => z.fiAnio == x.Key && z.fcInmueble == "Reforma 80").Select(z => z.fiMonto).ToList())
                }).ToList();

            var porPrimaveraBucareli24 = resultado.Where(x => x.fcInmueble == "Bucareli 24")
                .GroupBy(x => x.fiAnio)
                .OrderBy(x => x.Count())
                .Select(x => new
                {
                    anio = x.Key.ToString(),
                    monto = MontoAnualInt(resultado.Where(z => z.fiAnio == x.Key && z.fcInmueble == "Bucareli 24").Select(z => z.fiMonto).ToList())
                }).ToList();

            var porPrimaveraInsur1888 = resultado.Where(x => x.fcInmueble == "Av. Insurgentes Sur 1888")
                .GroupBy(x => x.fiAnio)
                .OrderBy(x => x.Count())
                .Select(x => new
                {
                    anio = x.Key.ToString(),
                    monto = MontoAnualInt(resultado.Where(z => z.fiAnio == x.Key && z.fcInmueble == "Av. Insurgentes Sur 1888").Select(z => z.fiMonto).ToList())
                }).ToList();

            var porPrimaveraRevo1886 = resultado.Where(x => x.fcInmueble == "Revolución 1886")
                .GroupBy(x => x.fiAnio)
                .OrderBy(x => x.Count())
                .Select(x => new
                {
                    anio = x.Key.ToString(),
                    monto = MontoAnualInt(resultado.Where(z => z.fiAnio == x.Key && z.fcInmueble == "Revolución 1886").Select(z => z.fiMonto).ToList())
                }).ToList();

            var porPrimaveraCanoa79 = resultado.Where(x => x.fcInmueble == "Canoa 79")
                .GroupBy(x => x.fiAnio)
                .OrderBy(x => x.Count())
                .Select(x => new
                {
                    anio = x.Key.ToString(),
                    monto = MontoAnualInt(resultado.Where(z => z.fiAnio == x.Key && z.fcInmueble == "Canoa 79").Select(z => z.fiMonto).ToList())
                }).ToList();

            var porPrimaveraCamelia = resultado.Where(x => x.fcInmueble == "Camelia 35")
                .GroupBy(x => x.fiAnio)
                .OrderBy(x => x.Count())
                .Select(x => new
                {
                    anio = x.Key.ToString(),
                    monto = MontoAnualInt(resultado.Where(z => z.fiAnio == x.Key && z.fcInmueble == "Camelia 35").Select(z => z.fiMonto).ToList())
                }).ToList();

            var porPrimaveraAjusco170 = resultado.Where(x => x.fcInmueble == "Picacho Ajusco 170")
                .GroupBy(x => x.fiAnio)
                .OrderBy(x => x.Count())
                .Select(x => new
                {
                    anio = x.Key.ToString(),
                    monto = MontoAnualInt(resultado.Where(z => z.fiAnio == x.Key && z.fcInmueble == "Picacho Ajusco 170").Select(z => z.fiMonto).ToList())
                }).ToList();

            var porPrimaveraRevo1340 = resultado.Where(x => x.fcInmueble == "Av. Revolución 1340")
                .GroupBy(x => x.fiAnio)
                .OrderBy(x => x.Count())
                .Select(x => new
                {
                    anio = x.Key.ToString(),
                    monto = MontoAnualInt(resultado.Where(z => z.fiAnio == x.Key && z.fcInmueble == "Av. Revolución 1340").Select(z => z.fiMonto).ToList())
                }).ToList();

            var porPrimaveraGM = resultado.Where(x => x.fcInmueble == "Gabriel Mancera No. 742")
                .GroupBy(x => x.fiAnio)
                .OrderBy(x => x.Count())
                .Select(x => new
                {
                    anio = x.Key.ToString(),
                    monto = MontoAnualInt(resultado.Where(z => z.fiAnio == x.Key && z.fcInmueble == "Gabriel Mancera No. 742").Select(z => z.fiMonto).ToList())
                }).ToList();

            var porPrimaveraParques = resultado.Where(x => x.fcInmueble == "Circuito de los Parques No. 256-B")
                .GroupBy(x => x.fiAnio)
                .OrderBy(x => x.Count())
                .Select(x => new
                {
                    anio = x.Key.ToString(),
                    monto = MontoAnualInt(resultado.Where(z => z.fiAnio == x.Key && z.fcInmueble == "Circuito de los Parques No. 256-B").Select(z => z.fiMonto).ToList())
                }).ToList();

            var porPrimaveraEstrella = resultado.Where(x => x.fcInmueble == "Cerro Estrella No. 33")
                .GroupBy(x => x.fiAnio)
                .OrderBy(x => x.Count())
                .Select(x => new
                {
                    anio = x.Key.ToString(),
                    monto = MontoAnualInt(resultado.Where(z => z.fiAnio == x.Key && z.fcInmueble == "Cerro Estrella No. 33").Select(z => z.fiMonto).ToList())
                }).ToList();

            var porPrimaveraIRP = resultado.Where(x => x.fcInmueble == "Ignacio Ramos Praslow 105")
                .GroupBy(x => x.fiAnio)
                .OrderBy(x => x.Count())
                .Select(x => new
                {
                    anio = x.Key.ToString(),
                    monto = MontoAnualInt(resultado.Where(z => z.fiAnio == x.Key && z.fcInmueble == "Ignacio Ramos Praslow 105").Select(z => z.fiMonto).ToList())
                }).ToList();

            var porPrimaveraGuerrero144 = resultado.Where(x => x.fcInmueble == "Guerrero 144")
                .GroupBy(x => x.fiAnio)
                .OrderBy(x => x.Count())
                .Select(x => new
                {
                    anio = x.Key.ToString(),
                    monto = MontoAnualInt(resultado.Where(z => z.fiAnio == x.Key && z.fcInmueble == "Guerrero 144").Select(z => z.fiMonto).ToList())
                }).ToList();

            var porPrimaveraRevo1884 = resultado.Where(x => x.fcInmueble == "Revolucion 1884")
                .GroupBy(x => x.fiAnio)
                .OrderBy(x => x.Count())
                .Select(x => new
                {
                    anio = x.Key.ToString(),
                    monto = MontoAnualInt(resultado.Where(z => z.fiAnio == x.Key && z.fcInmueble == "Revolucion 1884").Select(z => z.fiMonto).ToList())
                }).ToList();

            var porPrimaveraPico = resultado.Where(x => x.fcInmueble == "Pico de Tolima")
                .GroupBy(x => x.fiAnio)
                .OrderBy(x => x.Count())
                .Select(x => new
                {
                    anio = x.Key.ToString(),
                    monto = MontoAnualInt(resultado.Where(z => z.fiAnio == x.Key && z.fcInmueble == "Pico de Tolima").Select(z => z.fiMonto).ToList())
                }).ToList();

            var primavera = resultado
                .GroupBy(x => x.fiAnio)
                .OrderBy(x => x.Count())
                .Select(x => x.Key).ToList();

            var inmuebles = resultado
                .GroupBy(x => x.fcInmueble)
                .OrderBy(x => x.Count())
                .Select(x => x.Key).ToList();

            var periodo= resultado
                .GroupBy(x => x.fcPeriodo)
                .OrderBy(x => x.Count())
                .Select(x => x.Key).ToList();


            dynamic tablas = new ExpandoObject();
            tablas.totalPagado = totalPagado;
            tablas.pagado15 = pagado15;
            tablas.pagado16 = pagado16;
            tablas.pagado17 = pagado17;
            tablas.pagado18 = pagado18;
            tablas.pagado19 = pagado19;
            tablas.pagado20 = pagado20;
            tablas.pagos15 = pagos15;
            tablas.pagos16 = pagos16;
            tablas.pagos17 = pagos17;
            tablas.pagos18 = pagos18;
            tablas.pagos19 = pagos19;
            tablas.pagos20 = pagos20;
            tablas.porPrimaveraAjusco170 = porPrimaveraAjusco170;
            tablas.porPrimaveraBucareli24 = porPrimaveraBucareli24;
            tablas.porPrimaveraCamelia = porPrimaveraCamelia;
            tablas.porPrimaveraCanoa79 = porPrimaveraCanoa79;
            tablas.porPrimaveraEstrella = porPrimaveraEstrella;
            tablas.porPrimaveraGM = porPrimaveraGM;
            tablas.porPrimaveraGuerrero144 = porPrimaveraGuerrero144;
            tablas.porPrimaveraInsur1888 = porPrimaveraInsur1888;
            tablas.porPrimaveraIRP = porPrimaveraIRP;
            tablas.porPrimaveraParques = porPrimaveraParques;
            tablas.porPrimaveraPico = porPrimaveraPico;
            tablas.porPrimaveraReforma80 = porPrimaveraReforma80;
            tablas.porPrimaveraRevo1340 = porPrimaveraRevo1340;
            tablas.porPrimaveraRevo1884 = porPrimaveraRevo1884;
            tablas.porPrimaveraRevo1886 = porPrimaveraRevo1886;
            tablas.primavera = primavera;
            tablas.inmuebles = inmuebles;
            tablas.periodo = periodo;
            return tablas;
        }

        public ExpandoObject GetInformacionTratada()
        {
            var resultado = (from reg in context.PagoAguasTratadas
                             select new PagoAguasTratadas
                             {
                                 fcInmueble = reg.fcInmueble,
                                 fcMonto = reg.fcMonto,
                                 fdFecha = reg.fdFecha,
                                 pkClave = reg.pkClave
                             }).ToList();

            var pagado15 = MontoAnual(resultado.Where(x => x.fdFecha.Year == 2015).Select(x => x.fcMonto).ToList());
            var pagado16 = MontoAnual(resultado.Where(x => x.fdFecha.Year == 2016).Select(x => x.fcMonto).ToList());
            var pagado17 = MontoAnual(resultado.Where(x => x.fdFecha.Year == 2017).Select(x => x.fcMonto).ToList());
            var pagado18 = MontoAnual(resultado.Where(x => x.fdFecha.Year == 2018).Select(x => x.fcMonto).ToList());
            var pagado19 = MontoAnual(resultado.Where(x => x.fdFecha.Year == 2019).Select(x => x.fcMonto).ToList());
            var pagado20 = MontoAnual(resultado.Where(x => x.fdFecha.Year == 2020).Select(x => x.fcMonto).ToList());
            
            float totalPagado = 0;
            for (int i = 0; i < resultado.Count; i++)
            {
                totalPagado = totalPagado + float.Parse(resultado[i].fcMonto);
            }

            var pagos15 = resultado.Where(x => x.fdFecha.Year == 2015).GroupBy(x => x.fdFecha.Month)
                .Select(x => new
                {
                    mes = intaMes(x.Key),
                    monto = MontoMensual(x.Key, resultado,2015)
                }).ToList();

            var pagos16 = resultado.Where(x => x.fdFecha.Year == 2016).GroupBy(x => x.fdFecha.Month)
                .Select(x => new
                {
                    mes = intaMes(x.Key),
                    monto = MontoMensual(x.Key, resultado,2016)
                }).ToList();

            var pagos17 = resultado.Where(x => x.fdFecha.Year == 2017).GroupBy(x => x.fdFecha.Month)
                .Select(x => new
                {
                    mes = intaMes(x.Key),
                    monto = MontoMensual(x.Key, resultado,2017)
                }).ToList();

            var pagos18 = resultado.Where(x => x.fdFecha.Year == 2018).GroupBy(x => x.fdFecha.Month)
                .Select(x => new
                {
                    mes = intaMes(x.Key),
                    monto = MontoMensual(x.Key, resultado,2018)
                }).ToList();

            var pagos19 = resultado.Where(x => x.fdFecha.Year == 2019).GroupBy(x => x.fdFecha.Month)
                .Select(x => new
                {
                    mes = intaMes(x.Key),
                    monto = MontoMensual(x.Key, resultado,2019)
                }).ToList();

            var pagos20 = resultado.Where(x => x.fdFecha.Year == 2020).GroupBy(x => x.fdFecha.Month)
                .Select(x => new
                {
                    mes = intaMes(x.Key),
                    monto = MontoMensual(x.Key, resultado,2020)
                }).ToList();

            

            var primaveraSL = resultado.Where(x=>x.fcInmueble== "San Lázaro")
                .GroupBy(x => x.fdFecha.Year)
                .OrderBy(x => x.Count())
                .Select(x => new
                {
                    anio = x.Key.ToString(),
                    monto = MontoAnualInt(resultado.Where(z => z.fdFecha.Year == x.Key && z.fcInmueble == "San Lázaro").Select(z => z.fcMonto).ToList())
                }).ToList();

            var primaveraIJF = resultado.Where(x => x.fcInmueble == "Instituto de la Judicatura Federal")
                .GroupBy(x => x.fdFecha.Year)
                .OrderBy(x => x.Count())
                .Select(x => new
                {
                    anio = x.Key.ToString(),
                    monto = MontoAnualInt(resultado.Where(z => z.fdFecha.Year == x.Key && z.fcInmueble == "Instituto de la Judicatura Federal").Select(z => z.fcMonto).ToList())
                }).ToList();

            var primavera = resultado
                .GroupBy(x => x.fdFecha.Year)
                .OrderBy(x => x.Count())
                .Select(x => x.Key).ToList();

            var inmuebles = resultado
                .GroupBy(x => x.fcInmueble)
                .OrderBy(x => x.Count())
                .Select(x => x.Key).ToList();

            var mes = resultado
                .GroupBy(x => x.fdFecha.Month)
                .OrderBy(x => x.Count())
                .Select(x => x.Key).ToList();


            dynamic tablas = new ExpandoObject();
            tablas.totalpagado = totalPagado;
            tablas.pagos15 = pagos15;
            tablas.pagos16 = pagos16;
            tablas.pagos17 = pagos17;
            tablas.pagos18 = pagos18;
            tablas.pagos19 = pagos19;
            tablas.pagos20 = pagos20;
            tablas.pagado15 = pagado15;
            tablas.pagado16 = pagado16;
            tablas.pagado17 = pagado17;
            tablas.pagado18 = pagado18;
            tablas.pagado19 = pagado19;
            tablas.pagado20 = pagado20;
            tablas.inmuebles = inmuebles;
            tablas.primavera = primavera;
            tablas.primaveraSl = primaveraSL;
            tablas.primaveraIJF = primaveraIJF;
            tablas.mes = mes;

            return tablas;
        }

        
        public double MontoAnual(List<double?> pagos)
        {
            double monto = 0;
            for (int i = 0; i < pagos.Count; i++)
            {
                if (pagos[i] == null)
                {
                    monto = monto + 0;
                }
                else
                {
                    monto = (double)(monto + pagos[i]);
                }
            }
            return monto;
        }


        public float MontoAnual(List<string> pagos)
        {
            float monto = 0;
            for (int i = 0; i < pagos.Count; i++)
            {
                monto = monto + float.Parse(pagos[i]);
            }
            return monto;
        }

        public int MontoAnualInt(List<double?> pagos)
        {
            double monto = 0;
            for (int i = 0; i < pagos.Count; i++)
            {
                if (pagos[i] == null) { }
                else{monto = (double)(monto + pagos[i]);}
            }
            return Convert.ToInt32(monto);
        }

        public int MontoAnualInt(List<string> pagos)
        {
            float monto = 0;
            for (int i = 0; i < pagos.Count; i++)
            {
                monto = monto + float.Parse(pagos[i]);
            }
            int wer = Convert.ToInt32(monto);
            return wer;
        }

        public int MontoMensual(string mes, List<PagoLuz> resultado)
        {
            var qwed = resultado.Where(x => x.fcMes == mes)
                .Select(x => new
                {
                    paramonto = x.fiCantidad
                }).ToList();

            double trg = 0;

            for(int i = 0; i < qwed.Count; i++)
            {
                if (qwed[i].paramonto == null)
                {

                }
                else
                {
                    trg = (double)(trg + qwed[i].paramonto);
                }
            }
            return Convert.ToInt32(trg);
        }

        public int MontoMensual(string periodo, List<PagoAguaPotable> resultado, int primavera)
        {
            var qwed = resultado.Where(x => x.fiAnio == primavera).GroupBy(x=>x.fcPeriodo)
                .Select(x=>new
                {
                    paraMonto=x.AsQueryable()
                }).ToList();

            double trg = 0;

            for (int i = 0; i < qwed.Count(); i++)
            {
                foreach (var des in qwed[i].paraMonto)
                {
                    if (des.fcPeriodo == periodo)
                    {
                        if (des.fiMonto == null)
                        {

                        }
                        else
                        {
                            trg = (double)(trg + des.fiMonto);
                        }
                    }
                }
            }

            return Convert.ToInt32(trg);
        }
        public int MontoMensual(int mes, List<PagoAguasTratadas> resultado, int primavera)
        {
            var sdfsd = resultado.Where(x => x.fdFecha.Year == primavera).GroupBy(x => x.fdFecha.Month)
                .Select(x => new
                {
                    paraMonto = x.AsQueryable()
                }).ToList();

            float fersd = 0;

            for (int i = 0; i < sdfsd.Count(); i++)
            {
                foreach (var dea in sdfsd[i].paraMonto)
                {
                    if (dea.fdFecha.Month == mes)
                    {
                        fersd = fersd + float.Parse(dea.fcMonto);
                    }
                }
            }

            var kyku=fersd.ToString();

            for(int i = 0; i < kyku.Length; i++)
            {
                if (kyku[i] == '.')
                {
                    kyku = kyku.Substring(0, i);
                    break;
                }

            }

            return Int32.Parse(kyku);
        }

        public int mesaInt (string cadena)
        {
            int mes = 0;
            switch (cadena)
            {
                case "Enero":
                    mes = 1;
                    break;

                case "Febrero":
                    mes = 2;
                    break;

                case "Marzo":
                    mes = 3;
                    break;

                case "Abril":
                    mes = 4;
                    break;

                case "Mayo":
                    mes = 5;
                    break;

                case "Junio":
                    mes = 6;
                    break;

                case "Julio":
                    mes = 7;
                    break;

                case "Agosto":
                    mes = 8;
                    break;

                case "Septiembre":
                    mes = 9;
                    break;

                case "Octubre":
                    mes = 10;
                    break;

                case "Noviembre":
                    mes = 11;
                    break;

                case "Diciembre":
                    mes = 12;
                    break;

                default:
                    mes = 0;
                    break;
            }
            return mes;
        }


        public string intaMes(int entero)
        {
            string mes = null;
            switch (entero)
            {
                case 1:
                    mes = "Enero";
                    break;
                case 2:
                    mes = "Febrero";
                    break;
                case 3:
                    mes = "Marzo";
                    break;
                case 4:
                    mes = "Abril";
                    break;
                case 5:
                    mes = "Mayo";
                    break;
                case 6:
                    mes = "Junio";
                    break;
                case 7:
                    mes = "Julio";
                    break;
                case 8:
                    mes = "Agosto";
                    break;
                case 9:
                    mes = "Septiembre";
                    break;
                case 10:
                    mes = "Octubre";
                    break;
                case 11:
                    mes = "Noviembre";
                    break;
                case 12:
                    mes = "Diciembre";
                    break;
                default:
                    mes = "Hubo un error";
                    break;
            }

            return mes;
        }
    }
}
