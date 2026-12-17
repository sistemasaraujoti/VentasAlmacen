CREATE proc [dbo].[usp_Reporte_Anual_Compras_Ventas_Graficos]
@xaño int,
@xaño2 int,
@cantidadAños int
as
/*declare @año int
declare @año2 int*/
set @xaño=@xaño-@cantidadAños
set @xaño2=@xaño2
------------------------------------------------------------------------------------------------------------------------------------------------------------
declare @tabla table
(
xañoCompras int,
importeCompras money
)

declare @tabla2 table
(
xañoVentas int,
importeVentas money
)

while @xaño2>=@xaño
begin

	if not exists(select 1 from DocumentoCompraCabecera where estado='A'and YEAR(fec_emision)=convert(char(4),@xaño2)  group by YEAR(fec_emision))
	begin 
	insert into @tabla values(@xaño2,0.00)
	end
	else
	begin 
	insert into @tabla   select YEAR(fec_emision)as año, sum(importe)as importe from DocumentoCompraCabecera where estado='A'
	and YEAR(fec_emision)=convert(char(4),@xaño2)  group by YEAR(fec_emision)
	end
	------------------------------debajo ventas 
	if not exists(select 1 from DocumentoVentaCabecera where estado='A'and YEAR(fec_emision)=convert(char(4),@xaño2)  group by YEAR(fec_emision))
	begin 
	insert into @tabla2 values(@xaño2,0.00)
	end
	else
	begin 
	insert into @tabla2   select YEAR(fec_emision)as año, sum(importe)as importe from DocumentoVentaCabecera where estado='A'
	and YEAR(fec_emision)=convert(char(4),@xaño2)  group by YEAR(fec_emision)
	end

set	@xaño2=@xaño2-1
end

--select*from @tabla
declare @compras table
(
xañoCompras int,
importeCompras money,
totalcompras money
)
declare @total money
set @total=(select sum(importeCompras)from  @tabla)
insert into @compras select *,round((isnull(sum(importeCompras),0.00)/@total)*100,0)as totalcompras from @tabla group by xañoCompras, importeCompras order by xañoCompras desc

declare @ventas table
(
xañoVenta int,
importeVentas money,
totalventas money
)
declare @total2 money
set @total2=(select sum(importeVentas)from  @tabla2)
insert into @ventas select *,round((isnull(sum(importeVentas),0.00)/@total2)*100,0)as totalventas from @tabla2 group by xañoVentas, importeVentas order by xañoVentas desc


select c.xañoCompras as xaño,c.importeCompras,v.importeVentas  from @compras c
full join @ventas v
on c.xañoCompras=v.xañoVenta

GO

