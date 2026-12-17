CREATE proc usp_Reporte_min_max_lineal_por_mes
@año char(4)
as
declare @tabla table
(fecha varchar(2),
importe money
)
insert into @tabla
select month(dc.fec_emision) as fecha, sum(dc.importe)from documentocompracabecera dc 
where year(dc.fec_emision)=@año and dc.estado='A'group by month(dc.fec_emision)
union
select month(dv.fec_emision) as fecha, sum(dv.importe)from documentoventacabecera dv 
where year(dv.fec_emision)=@año and dv.estado='A'group by month(dv.fec_emision)
--select*from @tabla
select isnull( min(importe),0.00) as minimo,isnull(max(importe),0.00) as maximo from @tabla

GO

