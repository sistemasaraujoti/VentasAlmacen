CREATE proc usp_Reporte_Compras_Por_Proveedor
@fechainicio char(8),
@fechafin char(8)
as
select dc.ruc,p.razonsocial, sum(dc.importe)as importe,
(select sum(importe) from DocumentoCompraCabecera where convert(char(8),fec_emision,112) between @fechainicio and @fechafin and estado='A') as xtotal,
ROUND((sum(dc.importe)*100)/nullif(cast((select sum(importe) from DocumentoCompraCabecera where convert(char(8),fec_emision,112) between @fechainicio and @fechafin and estado='A')as float),0),2) as porcentaje
from DocumentoCompraCabecera dc
inner join proveedores p
on dc.codproveedor=p.codproveedor
where dc.estado='A' and convert(char(8),dc.fec_emision,112) between @fechainicio and @fechafin
group by dc.ruc,p.razonsocial order by  importe desc

GO

