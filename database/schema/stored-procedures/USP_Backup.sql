create Procedure [dbo].[USP_Backup]
--@ruta	varchar(200)
as
--print convert(varchar(2),getdate(),8)
declare @hora char(2) 


set @hora  = convert(varchar(2),getdate(),8)
 

 declare @fecha char(8) 
	set @fecha = convert(char(8),DATEADD(dd, -0,getdate()),112) --+ '-' + right(convert(char(7),getdate(),112),1)
  	   declare @ruta varchar(255) 
			
 	set @ruta = 'F:\VentasAlmacen_'+ @fecha+'.sys'
	
BACKUP DATABASE VentasAlmacen
 -- TO DISK = @ruta
  TO DISK = @ruta
   WITH INIT

GO

