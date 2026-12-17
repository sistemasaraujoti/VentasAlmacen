using System; 
using System.Collections.Generic; 
using System.Linq; 
using System.Text; 
using System.Threading.Tasks; 
using System.Data; 
using Microsoft.Practices.EnterpriseLibrary.Data; 
using System.Data.Common; 
 
namespace CapaDatos 
{ 
public class Helper 
{ 
  private Database db = null; 
  public Helper() 
  { 
    db = DatabaseFactory.CreateDatabase("cn"); 
  } 
 
   //Metodos Reader 
  public IDataReader Ejecutar_Reader(string strNomSP) 
  { 
   try 
   { 
     return db.ExecuteReader(strNomSP); 
   } 
    catch (Exception ex) 
    { 
        throw ex; 
    } 
   } 
 
  public IDataReader Ejecutar_Reader(string strNomSP,params object []Args) 
  { 
   try 
   { 
     return db.ExecuteReader(strNomSP,Args); 
   } 
    catch (Exception ex) 
    { 
        throw ex; 
    } 
   } 
 
  public IDataReader Ejecutar_Reader(string strNomSP, DbTransaction Trans) 
  { 
   try 
   { 
     return db.ExecuteReader(strNomSP,Trans); 
   } 
    catch (Exception ex) 
    { 
        throw ex; 
    } 
   } 
 
  public IDataReader Ejecutar_Reader(DbTransaction Trans, string strNomSP, params object []Args) 
  { 
   try 
   { 
     return db.ExecuteReader(Trans,strNomSP,Args); 
   } 
    catch (Exception ex) 
    { 
        throw ex; 
    } 
   } 
 
   //Metodos comando 
  public int Ejecutar_Comando(string strNomSP) 
  { 
   try 
   { 
     return db.ExecuteNonQuery(strNomSP); 
   } 
    catch (Exception ex) 
    { 
        throw ex; 
    } 
   } 
 
  public int Ejecutar_Comando(string strNomSP, params object []Args) 
  { 
   try 
   { 
     return db.ExecuteNonQuery(strNomSP,Args); 
   } 
    catch (Exception ex) 
    { 
        throw ex; 
    } 
   } 
 
  public int Ejecutar_Comando(string strNomSP, DbTransaction Trans) 
  { 
   try 
   { 
     return db.ExecuteNonQuery(strNomSP, Trans); 
   } 
    catch (Exception ex) 
    { 
        throw ex; 
    } 
   } 
 
  public int Ejecutar_Comando(string strNomSP, DbTransaction Trans ,params object[] Args) 
  { 
   try 
   { 
     return db.ExecuteNonQuery(strNomSP,Trans ,Args); 
   } 
    catch (Exception ex) 
    { 
        throw ex; 
    } 
   } 
 
   //Metodos escalar 
  public string Ejecutar_Scalar(string strNomSP) 
  { 
   try 
   { 
     return db.ExecuteScalar(strNomSP).ToString(); 
   } 
    catch (Exception ex) 
    { 
        throw ex; 
    } 
   } 
 
  public string Ejecutar_Scalar(string strNomSP,params object []Args) 
  { 
   try 
   { 
     return db.ExecuteScalar(strNomSP,Args).ToString(); 
   } 
    catch (Exception ex) 
    { 
        throw ex; 
    } 
   } 
 
  } 
 } 
 