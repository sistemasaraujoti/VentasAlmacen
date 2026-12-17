CREATE proc usp_Rpt_ingresos_En_Linea
@fechainicio char(8)
as
select dd.codproducto,p.descripcionproductos,m.descripcionmarca, u.descripcionunidadmedida,p.unidadesXcodunidad, Sum(dd.precioventa)*dd.cantidad as precioventa from DocumentoVentaDetalle dd
inner join DocumentoVentaCabecera dc
on dc.codocumento+dc.numero_serie+dc.numero_documento+dc.codlocal
= dd.codocumento+dd.numero_serie+dd.numero_documento+dd.codlocal
inner join productos p
on dd.codproducto=p.codproducto
inner join UnidadMedida u
on dd.codunidad=u.codunidad
inner join marcas m
on dd.codmarca=m.codmarca
where dc.estado='A' and convert(char(8), dd.fec_emision,112)=@fechainicio
group by dd.codproducto,p.descripcionproductos,m.descripcionmarca,u.descripcionunidadmedida,p.unidadesXcodunidad,dd.cantidad

GO

