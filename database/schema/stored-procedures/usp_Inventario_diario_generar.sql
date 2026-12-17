create proc usp_Inventario_diario_generar
as
declare @codproducto char(4)
declare @codcategoria char(3)
declare @codmarca char(4)
declare @codunidad char(2)
declare @codlocal char(2)
declare @stock int

declare Activa_cursor cursor for
select ad.[codproducto], ad.[codcategoria], ad.[codmarca], ad.[codunidad], ad.[codlocal], 
		ad.[stock] from AlmacenDetalle ad
		inner join almacen a on ad.codalmacen=a.codalmacen and a.estado='A'

		open Activa_cursor
	fetch next from Activa_cursor into
	@codproducto,@codcategoria,@codmarca,@codunidad,@codlocal,@stock
	 while @@Fetch_Status=0
	 begin
		if exists(select * from Inventario where codinventario=(select convert(char(8), GETDATE(),112)) and codproducto=@codproducto )
		begin
			update Inventario set stock=@stock where codinventario=(select convert(char(8), GETDATE(),112))and codproducto=@codproducto
		end
		else
		begin
			insert into Inventario values((select convert(char(8), GETDATE(),112)),@codproducto,@codcategoria,@codmarca,@codunidad,@codlocal,@stock,'12345678',GETDATE(),GETDATE())
		end
		Fetch Next From Activa_cursor 
		Into @codproducto,@codcategoria,@codmarca,@codunidad,@codlocal,@stock
	  end
	 CLOSE Activa_cursor
	 DeAllocate Activa_cursor

GO

