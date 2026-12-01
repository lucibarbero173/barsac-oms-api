using BarsacOMS.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace BarsacOMS.Api.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        public DbSet<Cliente> Clientes { get; set; }
        public DbSet<OrdenTrabajo> Ordenes { get; set; }
        public DbSet<DetallePedido> Detalles { get; set; }

        public DbSet<Producto> Productos { get; set; }
        public DbSet<PrecioProducto> PreciosProducto { get; set; }
        public DbSet<Proveedor> Proveedores { get; set; }
        public DbSet<MateriaPrima> MateriasPrimas { get; set; }
        public DbSet<Cobro> Cobros { get; set; }
        public DbSet<Pago> Pagos { get; set; }
        public DbSet<FichaProduccion> FichasProduccion { get; set; }
        public DbSet<DetalleFichaProduccion> DetallesFichaProduccion { get; set; }
        public DbSet<EntregaParcial> EntregasParciales { get; set; }
        public DbSet<Usuario> Usuarios { get; set; }
        public DbSet<PrendaUnidad> PrendasUnidad { get; set; }
        public DbSet<CostoProducto> CostosProducto { get; set; }
        public DbSet<GastoGeneral> GastosGenerales { get; set; }
        public DbSet<ConfiguracionCostos> ConfiguracionCostos { get; set; }
        public DbSet<SaldoInicialCuenta> SaldosInicialesCuenta { get; set; }
        public DbSet<MovimientoManualCuenta> MovimientosManualesCuenta { get; set; }
        public DbSet<Modista> Modistas { get; set; }
        public DbSet<TarifaModista> TarifasModista { get; set; }
        public DbSet<PagoModista> PagosModista { get; set; }
        public DbSet<PrendaExtraModista> PrendasExtraModista { get; set; }
        public DbSet<ChatMensaje> ChatMensajes { get; set; }
        public DbSet<ChatLectura> ChatLecturas { get; set; }
        public DbSet<ExtractoMovimiento> ExtractoMovimientos { get; set; }
        public DbSet<ConciliacionBanco> ConciliacionesBanco { get; set; }
        public DbSet<ConciliacionBarsac> ConciliacionesBarsac { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<FichaProduccion>(entity =>
            {
                entity.ToTable("ficha_produccion");
                entity.Property(e => e.Id).HasColumnName("id");
                entity.Property(e => e.OrdenId).HasColumnName("orden_id");
                entity.Property(e => e.Modista).HasColumnName("modista");
                entity.Property(e => e.EstadoFicha).HasColumnName("estado_ficha");
                entity.Property(e => e.ImagenDisenoBase64).HasColumnName("imagen_diseno_base64");
                entity.Property(e => e.RutaImpresion).HasColumnName("ruta_impresion");
                entity.Property(e => e.FechaImpresion).HasColumnName("fecha_impresion");
                entity.Property(e => e.ImpresoPorUsuarioId).HasColumnName("impreso_por_usuario_id");
                entity.Property(e => e.Entregada).HasColumnName("entregada");
                entity.Property(e => e.FechaEntregaFicha).HasColumnName("fecha_entrega_ficha");

                entity.HasOne(e => e.Orden)
                      .WithMany()
                      .HasForeignKey(e => e.OrdenId)
                      .OnDelete(DeleteBehavior.Cascade);

                // Mapeo explícito de la relación con DetalleFichaProduccion
                entity.HasMany(e => e.Items)
                      .WithOne()
                      .HasForeignKey(e => e.FichaProduccionId);

                // Relación con entregas parciales
                entity.HasMany(e => e.EntregasParciales)
                      .WithOne()
                      .HasForeignKey(e => e.FichaProduccionId);
            });

            modelBuilder.Entity<DetalleFichaProduccion>(entity =>
            {
                entity.ToTable("detalle_ficha_produccion");
                entity.Property(e => e.Id).HasColumnName("id");
                entity.Property(e => e.FichaProduccionId).HasColumnName("ficha_produccion_id");
                entity.Property(e => e.Producto).HasColumnName("producto");
                entity.Property(e => e.Cantidades).HasColumnName("cantidades");
                entity.Property(e => e.Talle).HasColumnName("talle");
                entity.Property(e => e.Numero).HasColumnName("numero");
                entity.Property(e => e.Nombre).HasColumnName("nombre");
                entity.Property(e => e.Detalle).HasColumnName("detalle");

                entity.Property(e => e.Archivo).HasColumnName("archivo");
                entity.Property(e => e.Impresion).HasColumnName("impresion");
                entity.Property(e => e.Calandra).HasColumnName("calandra");
                entity.Property(e => e.Corte).HasColumnName("corte");
                entity.Property(e => e.Entregado).HasColumnName("entregado");
                entity.Property(e => e.FechaEntrega).HasColumnName("fecha_entrega");

                entity.HasMany(e => e.Unidades)
                      .WithOne()
                      .HasForeignKey(u => u.DetalleFichaProduccionId)
                      .OnDelete(DeleteBehavior.Cascade);
            });

            // =====================
            // PRENDA UNIDAD (control por escaneo)
            // =====================
            modelBuilder.Entity<PrendaUnidad>(entity =>
            {
                entity.ToTable("prenda_unidad");

                entity.Property(e => e.Id).HasColumnName("id");
                entity.Property(e => e.DetalleFichaProduccionId).HasColumnName("detalle_ficha_produccion_id");

                entity.Property(e => e.DisenoListo).HasColumnName("diseno_listo");
                entity.Property(e => e.FechaDiseno).HasColumnName("fecha_diseno");
                entity.Property(e => e.DisenoPorUsuarioId).HasColumnName("diseno_por_usuario_id");

                entity.Property(e => e.CorteEstado).HasColumnName("corte_estado");
                entity.Property(e => e.CorteParteFaltante).HasColumnName("corte_parte_faltante");
                entity.Property(e => e.CorteDetalleFaltante).HasColumnName("corte_detalle_faltante");
                entity.Property(e => e.FechaCorte).HasColumnName("fecha_corte");
                entity.Property(e => e.CortadoPorUsuarioId).HasColumnName("cortado_por_usuario_id");
                entity.Property(e => e.FaltantePreparado).HasColumnName("faltante_preparado").HasDefaultValue(false);

                entity.Property(e => e.Controlada).HasColumnName("controlada");
                entity.Property(e => e.FechaControl).HasColumnName("fecha_control");
                entity.Property(e => e.ControladoPorUsuarioId).HasColumnName("controlado_por_usuario_id");

                entity.Property(e => e.ModistaId).HasColumnName("modista_id");
                entity.Property(e => e.FechaAsignacionModista).HasColumnName("fecha_asignacion_modista");
                entity.Property(e => e.Cosida).HasColumnName("cosida");
                entity.Property(e => e.FechaCosida).HasColumnName("fecha_cosida");
                entity.Property(e => e.PrecioCosido).HasColumnName("precio_cosido").HasPrecision(18, 2);
                entity.Property(e => e.PagoModistaId).HasColumnName("pago_modista_id");

                // Si se anula un pago, sus prendas vuelven a quedar "a pagar"
                entity.HasOne<PagoModista>()
                      .WithMany()
                      .HasForeignKey(e => e.PagoModistaId)
                      .OnDelete(DeleteBehavior.SetNull);

                entity.HasOne<Modista>()
                      .WithMany()
                      .HasForeignKey(e => e.ModistaId)
                      .OnDelete(DeleteBehavior.SetNull);

                entity.HasOne<Usuario>()
                      .WithMany()
                      .HasForeignKey(e => e.ControladoPorUsuarioId)
                      .OnDelete(DeleteBehavior.SetNull);

                entity.HasOne<Usuario>()
                      .WithMany()
                      .HasForeignKey(e => e.DisenoPorUsuarioId)
                      .OnDelete(DeleteBehavior.SetNull);

                entity.HasOne<Usuario>()
                      .WithMany()
                      .HasForeignKey(e => e.CortadoPorUsuarioId)
                      .OnDelete(DeleteBehavior.SetNull);
            });

            // =====================
            // ENTREGA PARCIAL (NUEVO)
            // =====================
            modelBuilder.Entity<EntregaParcial>(entity =>
            {
                entity.ToTable("EntregaParcial");

                entity.Property(e => e.Id).HasColumnName("Id");
                entity.Property(e => e.FichaProduccionId).HasColumnName("FichaProduccionId");
                entity.Property(e => e.Producto).HasColumnName("Producto");
                entity.Property(e => e.Cantidades).HasColumnName("Cantidades");
                entity.Property(e => e.Talle).HasColumnName("Talle");
                entity.Property(e => e.Numero).HasColumnName("Numero");
                entity.Property(e => e.Nombre).HasColumnName("Nombre");
                entity.Property(e => e.EstadoItem).HasColumnName("EstadoItem");
                entity.Property(e => e.FechaEntrega).HasColumnName("FechaEntrega");
            });

            // CLIENTE   
            modelBuilder.Entity<Cliente>(entity =>
            {
                entity.ToTable("cliente");

                entity.Property(e => e.Id).HasColumnName("id");
                entity.Property(e => e.Nombre).HasColumnName("nombre");
                entity.Property(e => e.Disciplina).HasColumnName("disciplina");
                entity.Property(e => e.Telefono).HasColumnName("telefono");
                entity.Property(e => e.Solicitante).HasColumnName("solicitante");
                entity.Property(e => e.ListaPrecios).HasColumnName("lista_precios");
                entity.Property(e => e.Localidad).HasColumnName("localidad");
            });

            //PAGOS
            modelBuilder.Entity<Pago>(entity =>
            {
                entity.ToTable("Pagos");
                entity.HasKey(p => p.Id);
                entity.Property(p => p.Proveedor).IsRequired().HasMaxLength(150);
                entity.Property(p => p.Concepto).IsRequired().HasMaxLength(100);
                entity.Property(p => p.MedioPago).IsRequired().HasMaxLength(50);
                entity.Property(p => p.Importe).HasPrecision(18, 2);
            });


            // ORDEN
            modelBuilder.Entity<OrdenTrabajo>(entity =>
            {
                entity.ToTable("orden_trabajo");

                entity.Property(e => e.Id).HasColumnName("id");
                entity.Property(e => e.ClienteId).HasColumnName("cliente_id");

                entity.Property(e => e.NombreCliente).HasColumnName("nombre_cliente");
                entity.Property(e => e.Telefono).HasColumnName("telefono");
                entity.Property(e => e.Solicitante).HasColumnName("solicitante");
                entity.Property(e => e.Disciplina).HasColumnName("disciplina");
                entity.Property(e => e.ListaPrecios).HasColumnName("lista_precios");

                entity.Property(e => e.FechaPedido).HasColumnName("fecha_pedido");
                entity.Property(e => e.FechaEntrega).HasColumnName("fecha_entrega");

                entity.Property(e => e.Estado).HasColumnName("estado");

                entity.Property(e => e.ImporteTotal).HasColumnName("importe_total");
                entity.Property(e => e.Descuento).HasColumnName("descuento").HasPrecision(18, 2).HasDefaultValue(0m);
                entity.Property(e => e.IvaPorcentaje).HasColumnName("iva_porcentaje").HasPrecision(5, 2).HasDefaultValue(0m);
                entity.Property(e => e.Iva).HasColumnName("iva").HasPrecision(18, 2).HasDefaultValue(0m);
                entity.Property(e => e.Senas).HasColumnName("senas");
                entity.Property(e => e.OtrosCobros).HasColumnName("otros_cobros");
                entity.Property(e => e.Saldo).HasColumnName("saldo");
                entity.Property(e => e.FormaPago).HasColumnName("forma_pago");
            });

            // =====================
            // COBRO
            // =====================
            modelBuilder.Entity<Cobro>(entity =>
            {
                entity.ToTable("cobros");

                entity.Property(e => e.Id).HasColumnName("id");
                entity.Property(e => e.OrdenId).HasColumnName("orden_id");
                entity.Property(e => e.FechaCobro).HasColumnName("fecha_cobro");
                entity.Property(e => e.ClienteId).HasColumnName("cliente_id");
                entity.Property(e => e.NombreCliente).HasColumnName("nombre_cliente");
                entity.Property(e => e.NombreOrdenante).HasColumnName("nombre_ordenante");
                entity.Property(e => e.Concepto).HasColumnName("concepto");
                entity.Property(e => e.MedioCobro).HasColumnName("medio_cobro");
                entity.Property(e => e.Importe).HasColumnName("importe");

                // Relación opcional con OrdenTrabajo
                entity.HasOne(c => c.Orden)
                      .WithMany()
                      .HasForeignKey(c => c.OrdenId)
                      .OnDelete(DeleteBehavior.SetNull);

                entity.HasMany(c => c.Asignaciones)
                      .WithOne()
                      .HasForeignKey(a => a.CobroId)
                      .OnDelete(DeleteBehavior.Cascade);
            });

            modelBuilder.Entity<CobroAsignacion>(entity =>
            {
                entity.ToTable("cobro_asignacion");

                entity.Property(e => e.Id).HasColumnName("id");
                entity.Property(e => e.CobroId).HasColumnName("cobro_id");
                entity.Property(e => e.OrdenId).HasColumnName("orden_id");
                entity.Property(e => e.Importe).HasColumnName("importe").HasPrecision(18, 2);

                entity.HasOne<OrdenTrabajo>()
                      .WithMany()
                      .HasForeignKey(e => e.OrdenId)
                      .OnDelete(DeleteBehavior.Cascade);
            });

            // =====================
            // CHAT INTERNO
            // =====================
            modelBuilder.Entity<ChatMensaje>(entity =>
            {
                entity.ToTable("chat_mensaje");

                entity.Property(e => e.Id).HasColumnName("id");
                entity.Property(e => e.Canal).HasColumnName("canal").HasMaxLength(100);
                entity.Property(e => e.UsuarioId).HasColumnName("usuario_id");
                entity.Property(e => e.NombreUsuario).HasColumnName("nombre_usuario").HasMaxLength(150);
                entity.Property(e => e.Estacion).HasColumnName("estacion").HasMaxLength(50);
                entity.Property(e => e.Texto).HasColumnName("texto").HasMaxLength(2000);
                entity.Property(e => e.Fecha).HasColumnName("fecha");

                entity.HasIndex(e => new { e.Canal, e.Id });
            });

            modelBuilder.Entity<ChatLectura>(entity =>
            {
                entity.ToTable("chat_lectura");

                entity.Property(e => e.Id).HasColumnName("id");
                entity.Property(e => e.UsuarioId).HasColumnName("usuario_id");
                entity.Property(e => e.Canal).HasColumnName("canal").HasMaxLength(100);
                entity.Property(e => e.UltimoMensajeLeidoId).HasColumnName("ultimo_mensaje_leido_id");

                entity.HasIndex(e => new { e.UsuarioId, e.Canal }).IsUnique();
            });

            // =====================
            // DETALLE
            // =====================
            modelBuilder.Entity<DetallePedido>(entity =>
            {
                entity.ToTable("detalle_pedido");

                entity.Property(e => e.Id).HasColumnName("id");
                entity.Property(e => e.OrdenId).HasColumnName("orden_id");

                entity.Property(e => e.ProductoId).HasColumnName("producto_id");
                entity.Property(e => e.Talle).HasColumnName("talle");
                entity.Property(e => e.Cantidad).HasColumnName("cantidad");

                entity.Property(e => e.PrecioUnitario).HasColumnName("precio_unitario");
                entity.Property(e => e.Total).HasColumnName("total");
            });

            // =====================
            // PROVEEDOR
            // =====================
            modelBuilder.Entity<Proveedor>(entity =>
            {
                entity.ToTable("proveedores");

                entity.Property(e => e.Id).HasColumnName("id");
                entity.Property(e => e.Nombre).HasColumnName("nombre");
                entity.Property(e => e.Tipo).HasColumnName("tipo");
                entity.Property(e => e.Telefono).HasColumnName("telefono");
            });

            // =====================
            // PRODUCTO
            // =====================
            modelBuilder.Entity<Producto>(entity =>
            {
                entity.ToTable("producto");

                entity.Property(e => e.Id).HasColumnName("id");
                entity.Property(e => e.Nombre).HasColumnName("nombre");
            });

            // =====================
            // MATERIA PRIMA
            // =====================
            modelBuilder.Entity<MateriaPrima>(entity =>
            {
                entity.ToTable("materias_primas");

                entity.Property(e => e.Id).HasColumnName("id");
                entity.Property(e => e.NroArticulo).HasColumnName("nro_articulo");
                entity.Property(e => e.Nombre).HasColumnName("nombre");
                entity.Property(e => e.Tipo).HasColumnName("tipo");

                entity.Property(e => e.MetrosRindePorKilo).HasColumnName("metros_rinde_por_kilo");
                entity.Property(e => e.PrecioPorKilo).HasColumnName("precio_por_kilo");

                entity.Property(e => e.Color).HasColumnName("color");
                entity.Property(e => e.PrecioPorLitro).HasColumnName("precio_por_litro");

                entity.Property(e => e.Gramaje).HasColumnName("gramaje");
                entity.Property(e => e.MetrosPorRollo).HasColumnName("metros_por_rollo");
                entity.Property(e => e.PrecioPorRollo).HasColumnName("precio_por_rollo");

                entity.Property(e => e.ProveedorId).HasColumnName("proveedor_id");
            });

            // =====================
            // USUARIOS
            // =====================
            modelBuilder.Entity<Usuario>(entity =>
            {
                entity.ToTable("usuarios");

                entity.Property(e => e.Id).HasColumnName("id");
                entity.Property(e => e.Nombre).HasColumnName("nombre");
                entity.Property(e => e.Email).HasColumnName("email");
                entity.Property(e => e.PasswordHash).HasColumnName("password_hash");
                entity.Property(e => e.Rol).HasColumnName("rol");
                entity.Property(e => e.Activo).HasColumnName("activo");
                entity.Property(e => e.CreatedAt).HasColumnName("created_at");
                entity.Property(e => e.FotoBase64).HasColumnName("foto_base64");
            });

            // =====================
            // COSTEADOR
            // =====================
            modelBuilder.Entity<CostoProducto>(entity =>
            {
                entity.ToTable("costo_producto");

                entity.Property(e => e.Id).HasColumnName("id");
                entity.Property(e => e.ProductoId).HasColumnName("producto_id");
                entity.Property(e => e.MateriaPrimaTelaId).HasColumnName("materia_prima_tela_id");
                entity.Property(e => e.PrendasPorKg).HasColumnName("prendas_por_kg");
                entity.Property(e => e.Scrap).HasColumnName("scrap");
                entity.Property(e => e.Flete).HasColumnName("flete");
                entity.Property(e => e.Cierre).HasColumnName("cierre");
                entity.Property(e => e.ElasticoCapucha).HasColumnName("elastico_capucha");
                entity.Property(e => e.Impresion).HasColumnName("impresion");
                entity.Property(e => e.Confeccion).HasColumnName("confeccion");
                entity.Property(e => e.RemarquePorcentaje).HasColumnName("remarque_porcentaje");

                entity.HasIndex(e => e.ProductoId).IsUnique();

                entity.HasOne(e => e.Producto)
                      .WithMany()
                      .HasForeignKey(e => e.ProductoId)
                      .OnDelete(DeleteBehavior.Cascade);

                entity.HasOne(e => e.MateriaPrimaTela)
                      .WithMany()
                      .HasForeignKey(e => e.MateriaPrimaTelaId)
                      .OnDelete(DeleteBehavior.SetNull);
            });

            modelBuilder.Entity<GastoGeneral>(entity =>
            {
                entity.ToTable("gasto_general");

                entity.Property(e => e.Id).HasColumnName("id");
                entity.Property(e => e.Nombre).HasColumnName("nombre");
                entity.Property(e => e.MontoMensual).HasColumnName("monto_mensual");
                entity.Property(e => e.Tipo).HasColumnName("tipo");
            });

            modelBuilder.Entity<ConfiguracionCostos>(entity =>
            {
                entity.ToTable("configuracion_costos");

                entity.Property(e => e.Id).HasColumnName("id");
                entity.Property(e => e.ProduccionMensualEstimada).HasColumnName("produccion_mensual_estimada");
            });

            // =====================
            // CONCILIACIÓN DE CUENTAS
            // =====================
            modelBuilder.Entity<SaldoInicialCuenta>(entity =>
            {
                entity.ToTable("saldo_inicial_cuenta");

                entity.Property(e => e.Id).HasColumnName("id");
                entity.Property(e => e.Cuenta).HasColumnName("cuenta");
                entity.Property(e => e.Fecha).HasColumnName("fecha");
                entity.Property(e => e.Monto).HasColumnName("monto");

                entity.HasIndex(e => e.Cuenta).IsUnique();
            });

            modelBuilder.Entity<MovimientoManualCuenta>(entity =>
            {
                entity.ToTable("movimiento_manual_cuenta");

                entity.Property(e => e.Id).HasColumnName("id");
                entity.Property(e => e.Cuenta).HasColumnName("cuenta");
                entity.Property(e => e.Fecha).HasColumnName("fecha");
                entity.Property(e => e.Concepto).HasColumnName("concepto");
                entity.Property(e => e.Monto).HasColumnName("monto");
                entity.Property(e => e.EsIngreso).HasColumnName("es_ingreso");

                entity.HasIndex(e => e.Cuenta);
            });

            // =====================
            // TESORERÍA (conciliación contra el extracto del banco)
            // =====================
            modelBuilder.Entity<ConciliacionBanco>(entity =>
            {
                entity.ToTable("conciliacion_banco");
                entity.Property(e => e.Id).HasColumnName("id");
                entity.Property(e => e.Cuenta).HasColumnName("cuenta").HasMaxLength(50);
                entity.Property(e => e.Fecha).HasColumnName("fecha");
                entity.Property(e => e.UsuarioId).HasColumnName("usuario_id");
                entity.Property(e => e.Automatica).HasColumnName("automatica");

                entity.HasMany(e => e.MovimientosBarsac)
                      .WithOne()
                      .HasForeignKey(e => e.ConciliacionBancoId)
                      .OnDelete(DeleteBehavior.Cascade);

                entity.HasIndex(e => e.Cuenta);
            });

            modelBuilder.Entity<ConciliacionBarsac>(entity =>
            {
                entity.ToTable("conciliacion_barsac");
                entity.Property(e => e.Id).HasColumnName("id");
                entity.Property(e => e.ConciliacionBancoId).HasColumnName("conciliacion_banco_id");
                entity.Property(e => e.Origen).HasColumnName("origen").HasMaxLength(20);
                entity.Property(e => e.OrigenId).HasColumnName("origen_id");
                entity.Property(e => e.Importe).HasColumnName("importe").HasPrecision(18, 2);

                // Un cobro/pago/movimiento se concilia una sola vez
                entity.HasIndex(e => new { e.Origen, e.OrigenId }).IsUnique();
            });

            modelBuilder.Entity<ExtractoMovimiento>(entity =>
            {
                entity.ToTable("extracto_movimiento");
                entity.Property(e => e.Id).HasColumnName("id");
                entity.Property(e => e.Cuenta).HasColumnName("cuenta").HasMaxLength(50);
                entity.Property(e => e.Fecha).HasColumnName("fecha");
                entity.Property(e => e.Descripcion).HasColumnName("descripcion").HasMaxLength(500);
                entity.Property(e => e.Importe).HasColumnName("importe").HasPrecision(18, 2);
                entity.Property(e => e.SaldoBanco).HasColumnName("saldo_banco").HasPrecision(18, 2);
                entity.Property(e => e.Origen).HasColumnName("origen").HasMaxLength(200);
                entity.Property(e => e.FechaCarga).HasColumnName("fecha_carga");
                entity.Property(e => e.ConciliacionBancoId).HasColumnName("conciliacion_banco_id");

                // Al deshacer una conciliación, sus renglones del banco quedan sin conciliar
                entity.HasOne<ConciliacionBanco>()
                      .WithMany()
                      .HasForeignKey(e => e.ConciliacionBancoId)
                      .OnDelete(DeleteBehavior.SetNull);

                entity.HasIndex(e => new { e.Cuenta, e.Fecha });
            });

            // =====================
            // PRECIO PRODUCTO
            // =====================
            modelBuilder.Entity<PrecioProducto>(entity =>
            {
                entity.ToTable("precio_producto");

                entity.Property(e => e.Id).HasColumnName("id");
                entity.Property(e => e.ProductoId).HasColumnName("producto_id");

                entity.Property(e => e.Talle).HasColumnName("talle");
                entity.Property(e => e.TipoPago).HasColumnName("tipo_pago");
                entity.Property(e => e.Precio).HasColumnName("precio");
            });

            // =====================
            // MODISTAS Y TARIFAS
            // =====================
            modelBuilder.Entity<Modista>(entity =>
            {
                entity.ToTable("modista");

                entity.Property(e => e.Id).HasColumnName("id");
                entity.Property(e => e.Nombre).HasColumnName("nombre");
                entity.Property(e => e.UsuarioId).HasColumnName("usuario_id");
                entity.Property(e => e.Activa).HasColumnName("activa");

                entity.HasIndex(e => e.UsuarioId).IsUnique();

                entity.HasOne<Usuario>()
                      .WithMany()
                      .HasForeignKey(e => e.UsuarioId)
                      .OnDelete(DeleteBehavior.SetNull);

                entity.HasMany(e => e.Tarifas)
                      .WithOne()
                      .HasForeignKey(t => t.ModistaId)
                      .OnDelete(DeleteBehavior.Cascade);
            });

            modelBuilder.Entity<PagoModista>(entity =>
            {
                entity.ToTable("pago_modista");

                entity.Property(e => e.Id).HasColumnName("id");
                entity.Property(e => e.ModistaId).HasColumnName("modista_id");
                entity.Property(e => e.Fecha).HasColumnName("fecha");
                entity.Property(e => e.Importe).HasColumnName("importe").HasPrecision(18, 2);
                entity.Property(e => e.CantidadPrendas).HasColumnName("cantidad_prendas");
                entity.Property(e => e.Nota).HasColumnName("nota");
                entity.Property(e => e.PagoId).HasColumnName("pago_id");

                entity.HasOne<Modista>()
                      .WithMany()
                      .HasForeignKey(e => e.ModistaId)
                      .OnDelete(DeleteBehavior.Restrict);

                entity.HasOne<Pago>()
                      .WithMany()
                      .HasForeignKey(e => e.PagoId)
                      .OnDelete(DeleteBehavior.SetNull);
            });

            modelBuilder.Entity<PrendaExtraModista>(entity =>
            {
                entity.ToTable("prenda_extra_modista");

                entity.Property(e => e.Id).HasColumnName("id");
                entity.Property(e => e.ModistaId).HasColumnName("modista_id");
                entity.Property(e => e.FichaProduccionId).HasColumnName("ficha_produccion_id");
                entity.Property(e => e.Producto).HasColumnName("producto");
                entity.Property(e => e.Cantidad).HasColumnName("cantidad");
                entity.Property(e => e.Nota).HasColumnName("nota");
                entity.Property(e => e.FechaCarga).HasColumnName("fecha_carga");
                entity.Property(e => e.Estado).HasColumnName("estado");
                entity.Property(e => e.FechaRevision).HasColumnName("fecha_revision");
                entity.Property(e => e.PrecioUnitario).HasColumnName("precio_unitario").HasPrecision(18, 2);
                entity.Property(e => e.PagoModistaId).HasColumnName("pago_modista_id");

                entity.HasOne<Modista>()
                      .WithMany()
                      .HasForeignKey(e => e.ModistaId)
                      .OnDelete(DeleteBehavior.Restrict);

                entity.HasOne<FichaProduccion>()
                      .WithMany()
                      .HasForeignKey(e => e.FichaProduccionId)
                      .OnDelete(DeleteBehavior.Cascade);

                // Si se anula el pago, el extra vuelve a quedar "a pagar"
                entity.HasOne<PagoModista>()
                      .WithMany()
                      .HasForeignKey(e => e.PagoModistaId)
                      .OnDelete(DeleteBehavior.SetNull);
            });

            modelBuilder.Entity<TarifaModista>(entity =>
            {
                entity.ToTable("tarifa_modista");

                entity.Property(e => e.Id).HasColumnName("id");
                entity.Property(e => e.ModistaId).HasColumnName("modista_id");
                entity.Property(e => e.ProductoId).HasColumnName("producto_id");
                entity.Property(e => e.Precio).HasColumnName("precio").HasPrecision(18, 2);

                entity.HasIndex(e => new { e.ModistaId, e.ProductoId }).IsUnique();

                entity.HasOne(e => e.Producto)
                      .WithMany()
                      .HasForeignKey(e => e.ProductoId)
                      .OnDelete(DeleteBehavior.Cascade);
            });
        }
    }
}
