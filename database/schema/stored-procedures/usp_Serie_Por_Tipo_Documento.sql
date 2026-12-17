CREATE proc usp_Serie_Por_Tipo_Documento
@codocumento char(2)
as

declare @fila int 

set @fila= (select count(numero_serie) from SerieCorrelativo where codocumento=@codocumento and estado='A')

if (@fila>=1)
begin
select numero_serie from SerieCorrelativo where codocumento=@codocumento and estado='A'
end
else
begin
select ''as numero_serie
end

GO

