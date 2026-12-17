CREATE proc [dbo].[usp_Reporte_Anual_Compras]
@xaño int,
@xaño2 int,
@cantidadAños int
as
/*declare @año int
declare @año2 int*/
set @xaño=@xaño-@cantidadAños
set @xaño2=@xaño2

declare @tabla table
(
año char(4),
importe money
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

set	@xaño2=@xaño2-1
end

--select*from @tabla
declare @total money
set @total=(select sum(importe)from  @tabla)
select *,Round( (sum(importe)*100)/nullif(cast((select sum(importe) from @tabla)as float),0),2)as porcentaje  from @tabla group by año, importe order by año desc

GO

