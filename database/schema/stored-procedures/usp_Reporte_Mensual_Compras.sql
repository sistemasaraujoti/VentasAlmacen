CREATE proc [dbo].[usp_Reporte_Mensual_Compras]
@año char(4)
as

/*declare @tabla table
(
año char(4),
xmes varchar(20),
importe money,
xtotal money
)
insert into @tabla*/ select convert(char(4),YEAR(fec_emision))as año, case when MONTH(fec_emision)='1'then 'ENERO'
		 when MONTH(fec_emision)='2'then 'FEBRERO'
		 when MONTH(fec_emision)='3'then 'MARZO'
		 when MONTH(fec_emision)='4'then 'ABRIL'
		 when MONTH(fec_emision)='5'then 'MAYO'
		 when MONTH(fec_emision)='6'then 'JUNIO'
		 when MONTH(fec_emision)='7'then 'JULIO'
		 when MONTH(fec_emision)='8'then 'AGOSTO'
		 when MONTH(fec_emision)='9'then 'SEPTIEMBRE'
		 when MONTH(fec_emision)='10'then 'OCTUBRE'
		 when MONTH(fec_emision)='11'then 'NOVIEMBRE'
		 when MONTH(fec_emision)='12'then 'DICIEMBRE'END AS xmes
		, sum(importe)as importe ,
		(select sum(importe) from DocumentoCompraCabecera where estado='A'and YEAR(fec_emision)=@año)as xtotal,/*
		round((isnull(sum(importe),0.00)/(select sum(importe) from DocumentoCompraCabecera where estado='A'and YEAR(fec_emision)=@año))*100,2)
		as porcentaje*/
		Round((sum(importe)*100)/nullif(cast((select sum(importe) from DocumentoCompraCabecera where estado='A'and YEAR(fec_emision)=@año)as float),0),2) as porcentaje
		 from DocumentoCompraCabecera where estado='A' and YEAR(fec_emision)=@año
group by MONTH(fec_emision),YEAR(fec_emision) order by YEAR(fec_emision)

GO

