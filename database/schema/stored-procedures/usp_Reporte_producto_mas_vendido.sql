create proc [dbo].[usp_Reporte_producto_mas_vendido]
@fechainicio char(8),
@fechafin char(8)
as
select dd.codproducto, p.descripcionproductos,m.descripcionmarca,u.descripcionunidadmedida,p.unidadesXcodunidad, sum(dd.cantidad)as cantidad 
from documentoventadetalle dd
inner join documentoventacabecera dc
on dd.codocumento+dd.numero_serie+dd.numero_documento+dd.codlocal
=dc.codocumento+dc.numero_serie+dc.numero_documento+dc.codlocal
inner join productos p
on dd.codproducto+dd.codmarca+dd.codcategoria+dd.codunidad+dd.codlocal
=p.codproducto+p.codmarca+p.codcategoria+p.codunidad+p.codlocal
inner join marcas m
on dd.codmarca+dd.codlocal
=   m.codmarca+m.codlocal
inner join unidadmedida u
on dd.codunidad+dd.codlocal
=  u.codunidad+u.codlocal
where dc.estado='A' and convert(char(8),dd.fec_emision,112)between @fechainicio and @fechafin
group by dd.codproducto, p.descripcionproductos,m.descripcionmarca,u.descripcionunidadmedida,p.unidadesXcodunidad order by sum(dd.cantidad) desc

GO

