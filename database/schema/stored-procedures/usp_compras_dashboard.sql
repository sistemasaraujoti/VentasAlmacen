CREATE proc [dbo].[usp_compras_dashboard]--'12'
@mes int
as
declare /*@mes int,*/ @incremento int, @totalanual money 
--set @mes= (select MONTH(getdate()))
set @incremento=1
--select @mes
set @totalanual=(select isnull(sum(importe),0.00)as importe  from DocumentoCompraCabecera where YEAR(fec_emision)=YEAR(getdate()) and estado='A')
create table #Compras
(
mes int,
monto money,
porcentaje float
)

while @incremento<=@mes
begin
 --print @incremento
 insert into #Compras select @incremento as mes, isnull(sum(importe),0.00)as importe,case when @totalanual=0.00 then 0.00 else  round((isnull(sum(importe),0.00)/@totalanual)*100,1)end from DocumentoCompraCabecera where YEAR(fec_emision)=YEAR(getdate()) and MONTH(fec_emision)=@incremento
 set @incremento=@incremento+1
end
select mes,monto,porcentaje from #Compras

GO

