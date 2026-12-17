CREATE proc [dbo].[usp_DocumentoCompraDetalle_seleccionar]
@codocumento char(2),
@numero_serie char(3),
@numero_documento char(8),
@codlocal char(2),
@ruc char(11)
as
select p.codproducto,dd.cantindad, p.descripcionproductos+' '+um.descripcionunidadmedida+' '+ p.concentracion as producto, m.descripcionmarca, dd.preciocompra from productos p
inner join marcas m
on p.codmarca=m.codmarca
inner join DocumentoCompraDetalle dd
on dd.codproducto=p.codproducto
inner join DocumentoCompraCabecera dc
on dc.codocumento+dc.numero_serie+dc.numero_documento=
   dd.codocumento+dd.numero_serie+dd.numero_documento
inner join UnidadMedida um
on dd.codunidad=um.codunidad
where dd.numero_serie=@numero_serie and dd.numero_documento=@numero_documento and dd.codocumento=@codocumento and dd.codlocal=@codlocal
and dd.codproveedor=@ruc
order by dd.indice

GO

