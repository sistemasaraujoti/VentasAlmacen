CREATE proc [dbo].[usp_ventas_dashboard]--'12'
@mes int
as
declare /*@mes int,*/ @incremento int, @totalanual money 
--set @mes= (select MONTH(getdate()))
set @incremento=1
--select @mes
set @totalanual=(select isnull(sum(importe),0.00)as importe  from DocumentoVentaCabecera where YEAR(fec_emision)=YEAR(getdate()))
create table #Ventas
(
mes int,
monto money,
porcentaje float
)

while @incremento<=@mes
begin
 --print @incremento
 insert into #Ventas select @incremento as mes, isnull(sum(importe),0.00)as importe,case when @totalanual=0.00 then 0.00 else round((isnull(sum(importe),0.00)/@totalanual)*100,1)end from DocumentoVentaCabecera where YEAR(fec_emision)=YEAR(getdate()) and MONTH(fec_emision)=@incremento
 set @incremento=@incremento+1
end
select mes,monto,porcentaje from #Ventas

GO

