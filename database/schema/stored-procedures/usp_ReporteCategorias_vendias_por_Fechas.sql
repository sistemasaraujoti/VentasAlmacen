create proc usp_ReporteCategorias_vendias_por_Fechas
--DocumentoCompraDetalle
@fechainicio char(8),
@fechafin char(8)
as
select c.descripcioncategoria, dd.codcategoria,sum(dd.preciocompra*dd.cantindad) as total
into #Temp
from DocumentoCompraCabecera dc
inner join DocumentoCompraDetalle dd
on dc.codocumento+dc.numero_serie+dc.numero_documento+dc.codlocal+dc.codproveedor
=dd.codocumento+dd.numero_serie+dd.numero_documento+dd.codlocal+dd.codproveedor
inner join categorias c
on dd.codcategoria=c.codcategoria
where dc.estado='A' and convert(char(8),dc.fec_emision,112) between @fechainicio and @fechafin
group by c.descripcioncategoria, dd.codcategoria order by sum(dd.preciocompra*dd.cantindad)desc

select p.*,round((isnull(sum(total),0.00)/  (select sum(total)from #Temp)  )*100,1)as porcentaje from #Temp p
group by p.descripcioncategoria,p.codcategoria,p.total order by total desc

GO

