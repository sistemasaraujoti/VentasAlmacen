CREATE proc usp_DocumentoVentaDetalle_seleccionar
@codocumento char(2),
@numero_serie char(3),
@numero_documento char(8),
@codlocal char(2)
as
select p.codproducto,dd.cantidad, p.descripcionproductos+' '+m.descripcionmarca+' '+p.concentracion as producto,dd.precioventa from productos p
inner join marcas m
on p.codmarca=m.codmarca
inner join DocumentoVentaDetalle dd
on dd.codproducto=p.codproducto
inner join DocumentoVentaCabecera dc
on dc.codocumento+dc.numero_serie+dc.numero_documento=
   dd.codocumento+dd.numero_serie+dd.numero_documento
where dd.numero_serie=@numero_serie and dd.numero_documento=@numero_documento and dd.codocumento=@codocumento and dd.codlocal=@codlocal
order by dd.indice

GO

