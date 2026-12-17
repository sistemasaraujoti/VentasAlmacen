CREATE proc usp_Reporte_Ingresos_Egresos_Graficos_Lineales
@año char(4) as
--VENTAS
declare @tabla1 table
(
año char(4),
mes varchar(2),
importe money
)
declare @mesMaximo1 int, @mes1 int
set @mesMaximo1= (select max(month(fec_emision))from DocumentoVentaCabecera where YEAR(fec_emision)=@año and estado='A')
set @mes1=1
while (@mes1<=@mesMaximo1)
begin
	
	if not exists(select 1 from DocumentoVentaCabecera where year(fec_emision)=@año and month(fec_emision)=@mes1 )
	begin
		insert into @tabla1 select @año,@mes1,0.00
	end
	else
	begin
		insert into @tabla1 select convert(char(4), year(fec_emision)),convert(varchar(2),month(fec_emision)),sum(importe) from DocumentoVentaCabecera
							where year(fec_emision)=@año and month(fec_emision)=@mes1 and estado='A'
							group by convert(char(4), year(fec_emision)),convert(varchar(2),month(fec_emision)) order by convert(varchar(2),month(fec_emision)) desc
	end

set @mes1=@mes1+1
end

--select *from @tabla1

--COMPRAS
declare @tabla table
(
año char(4),
mes varchar(2),
importe money
)
declare @mesMaximo int, @mes int
set @mesMaximo= (select max(month(fec_emision))from DocumentoCompraCabecera where YEAR(fec_emision)=@año and estado='A')
set @mes=1
while (@mes<=@mesMaximo)
begin
	
	if not exists(select 1 from documentocompracabecera where year(fec_emision)=@año and month(fec_emision)=@mes )
	begin
		insert into @tabla select @año,@mes,0.00
	end
	else
	begin
		insert into @tabla select convert(char(4), year(fec_emision)),convert(varchar(2),month(fec_emision)),sum(importe) from documentocompracabecera
							where year(fec_emision)=@año and month(fec_emision)=@mes and estado='A'
							group by convert(char(4), year(fec_emision)),convert(varchar(2),month(fec_emision)) order by convert(varchar(2),month(fec_emision)) desc
	end

set @mes=@mes+1
end

--select *from @tabla


declare @tabla2 table
(
añocompra char(4),
mescompra int,
importecompra money,
añoventa char(4),
mesventa int,
importeventa money
)

insert into @tabla2 select case when c.año is null then v.año else c.año end as añocompra, 
	   case when c.mes is null then v.mes else c.mes end as mescompra, 
	   case when c.importe is null then 0.00 else c.importe end as importecompra ,
	   case when v.año is null then c.año else v.año end as añoventa,
	   case when v.mes is null then c.mes else v.mes end as mesventa,
	   case when v.importe is null then 0.00 else v.importe end as importeventa from @tabla c
FULL JOIN @tabla1 v
on c.mes=v.mes

select añocompra, case when mescompra='1'then 'ENE'
					WHEN mescompra='2'then 'FEB'
					WHEN mescompra='3'then 'MAR'
					WHEN mescompra='4'then 'ABR'
					WHEN mescompra='5'then 'MAYO'
					WHEN mescompra='6'then 'JUN'
					WHEN mescompra='7'then 'JUL'
					WHEN mescompra='8'then 'AGO'
					WHEN mescompra='9'then 'SEP'
					WHEN mescompra='10'then 'OCT'
					WHEN mescompra='11'then 'NOV'
					WHEN mescompra='12'then 'DIC' END as xmes,
mescompra,importecompra,añoventa,mesventa,importeventa from @tabla2

GO

