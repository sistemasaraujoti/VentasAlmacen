create proc usp_productos_editar
@codproducto char(4),
@codbarras varchar(20),
@descripcionproductos varchar(50),
@concentracion varchar(20),
@codmarca char(4),
@codcategoria char(3),
@codunidad char(2),
@unidadesXcodunidad int,
@estado char(1),
@stockminimo int,
@stockmaximo int,
@preciocompra money,
@precioventa money,
@codlocal char(2),
@codusuario varchar(20),
--@fecreg datetime,
@fecmod datetime
as
update productos set	codbarras =ISNULL(@codbarras,codbarras),
						descripcionproductos=ISNULL(@descripcionproductos,descripcionproductos),
						concentracion=ISNULL(@concentracion,concentracion),
						codmarca=ISNULL(@codmarca,codmarca),
						codcategoria=ISNULL(@codcategoria,codcategoria),
						codunidad=ISNULL(@codunidad,codunidad),
						unidadesXcodunidad=ISNULL(@unidadesXcodunidad,unidadesXcodunidad),
						estado=ISNULL(@estado,estado),
						stockminimo=ISNULL(@stockminimo,stockminimo),
						stockmaximo=ISNULL(@stockmaximo,stockmaximo),
						preciocompra=ISNULL(@preciocompra,preciocompra),
						precioventa=ISNULL(@precioventa,precioventa),
						codlocal=ISNULL(@codlocal,codlocal),
						codusuario=ISNULL(@codusuario,codusuario),
						fecmod=ISNULL(@fecmod,fecmod)
			where codproducto=@codproducto

			select [codproducto], [codbarras], [descripcionproductos], [concentracion], [codmarca], [codcategoria], [codunidad], [unidadesXcodunidad], [estado], [stockminimo], [stockmaximo], [preciocompra], [precioventa], [codlocal], [codusuario], [fecreg], [fecmod]
			from productos where codproducto=@codproducto

GO

