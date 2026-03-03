using System;
using System.IO; 
using System.Collections;
using System.Data;

namespace Acceliant.DatabaseExport
{	
	internal class SASHelper
	{
		const int RECORDLENGTH = 80;
		const int  ELEMENTLENGTH = 8;

		public SASHelper()
		{
			
		}

        

		public Hashtable createStandardHeaders(string dateTime,BinaryWriter bWriter)
		{			
			CharacterData elementHeader = createLibraryHeader();
			CharacterData elementHeaderData = createLibraryHeaderData("SAS 6","WIN.NT",dateTime);
			CharacterData elementDateModified = createDateModified(dateTime);
			Hashtable standardHeaders = new Hashtable();
			standardHeaders.Add(1,elementHeader);
			standardHeaders.Add(2,elementHeaderData);
			standardHeaders.Add(3,elementDateModified); 
			if ( bWriter != null)
			{	 
				elementHeader.writeContents(bWriter); 				
				elementHeaderData.writeContents(bWriter);
				elementDateModified.writeContents(bWriter);
			}
			return standardHeaders;
		}


		public CharacterData createLibraryHeader()
		{		
			CharacterData Obj = new CharacterData("HEADER RECORD*******LIBRARY HEADER RECORD!!!!!!!000000000000000000000000000000  ");
			return Obj;
		}


		public CharacterData createLibraryHeaderData(string sasVersion,string osName,string creationDate)
		{
			int i =0;
			char[] libdata = new char[RECORDLENGTH+1]; 
			char[] charsas = "SAS     ".ToCharArray();
			char[] charsaslib = "SASLIB  ".ToCharArray();
			for (i =0;i<(RECORDLENGTH+1);i++)
			{
				libdata[i] = Convert.ToChar(" ");
			}            
			i =0;			
			for(int k = 0;k<2;k++)
			{	
				for(int j=0;j<ELEMENTLENGTH;j++,i++)
				{
					libdata[i] = charsas[j];
				}
			}		
			for(int j=0;j<ELEMENTLENGTH;j++,i++)
			{
				libdata[i] = charsaslib[j];	
			}
			int length = sasVersion.Length;
			if(length > ELEMENTLENGTH)
				length = ELEMENTLENGTH;
            	
			for(int j=0;j<length;j++,i++)
			{
				libdata[i] = Convert.ToChar(sasVersion.Substring(j,1));
			}     
			i += ELEMENTLENGTH - length;			
			length = osName.Length;
            			
			if(length > ELEMENTLENGTH)
				length = ELEMENTLENGTH;

			for(int j=0;j<length;j++,i++)
			{
				libdata[i] = Convert.ToChar(osName.Substring(j,1));
			}
			i += ELEMENTLENGTH - length;			
			i +=24;
			length = creationDate.Length;
			if(length > 2*ELEMENTLENGTH)
				length = 2*ELEMENTLENGTH;

			for(int j=0;j<length;j++,i++)
			{
				libdata[i] = Convert.ToChar(creationDate.Substring(j,1));
			}
			libdata[RECORDLENGTH] = '\0';        
			CharacterData Obj = new CharacterData(libdata,RECORDLENGTH);
			return Obj;			
		}


		public CharacterData createDateModified(string creationDate)
		{
			char[] modifieddatedata = new char[RECORDLENGTH+1];
			int i = 0;

			for (i =0;i<(RECORDLENGTH+1);i++)
			{
				modifieddatedata[i] = Convert.ToChar(" ");
			}
			i = 0;

			int length = creationDate.Length;
			if(length > 2*ELEMENTLENGTH) 
				length = 2*ELEMENTLENGTH;

			for(int j=0;j<length;j++,i++)
			{
				modifieddatedata[i] = Convert.ToChar(creationDate.Substring(j,1));
			}
			modifieddatedata[RECORDLENGTH] = '\0';
			
			CharacterData Obj = new CharacterData(modifieddatedata,RECORDLENGTH);
			return Obj;
		}


        public CharacterData createMemberHeader()
		{			
			CharacterData Obj = new CharacterData("HEADER RECORD*******MEMBER  HEADER RECORD!!!!!!!000000000000000001600000000140  ");
			return Obj;
		}


		public CharacterData createDescriptorHeader()
		{
			CharacterData Obj = new CharacterData("HEADER RECORD*******DSCRPTR HEADER RECORD!!!!!!!000000000000000000000000000000  ");
			return Obj;
		}


		public CharacterData createMemberHeaderData(string sectionName,string sasVersion,string osName,string creationDate)
		{
			int i =0;
			char[] memberdata = new char[RECORDLENGTH+1]; 
			string charsas = "SAS     ";
			string charsasdata = "SASDATA ";
			for (i =0;i<(RECORDLENGTH+1);i++)
			{
				memberdata[i] = Convert.ToChar(" ");
			}            
			i =0;			
			for(int j=0;j<ELEMENTLENGTH;j++,i++)
			{
				memberdata[i] = Convert.ToChar(charsas.Substring(j,1));
			}

			int length = sectionName.Length;
			if(length > ELEMENTLENGTH)
				length = ELEMENTLENGTH;

			for(int j=0;j<length;j++,i++)
			{
				memberdata[i] = Convert.ToChar(sectionName.Substring(j,1));
			}
			i += ELEMENTLENGTH - length;			


			for(int j=0;j<ELEMENTLENGTH;j++,i++)
			{
				memberdata[i] = Convert.ToChar(charsasdata.Substring(j,1));	
			}
			
			length = sasVersion.Length;
			if(length > ELEMENTLENGTH)
				length = ELEMENTLENGTH;
            	
			for(int j=0;j<length;j++,i++)
			{
				memberdata[i] = Convert.ToChar(sasVersion.Substring(j,1));
			}     
			i += ELEMENTLENGTH - length;			
			length = osName.Length;
            			
			if(length > ELEMENTLENGTH)
				length = ELEMENTLENGTH;

			for(int j=0;j<length;j++,i++)
			{
				memberdata[i] = Convert.ToChar(osName.Substring(j,1));
			}
			i += ELEMENTLENGTH - length;			
			i +=24;
			length = creationDate.Length;
			if(length > 2*ELEMENTLENGTH)
				length = 2*ELEMENTLENGTH;

			for(int j=0;j<length;j++,i++)
			{
				memberdata[i] = Convert.ToChar(creationDate.Substring(j,1));
			}
			memberdata[RECORDLENGTH] = '\0';

			CharacterData Obj = new CharacterData(memberdata,RECORDLENGTH);
			return Obj; 
			
		}


		public CharacterData createNameStrHeader(short variablecount)
		{	
			string varCount = variablecount.ToString();
			varCount = varCount.PadLeft(4,Convert.ToChar("0")); 
			char[] data = "HEADER RECORD*******NAMESTR HEADER RECORD!!!!!!!000000000700000000000000000000  ".ToCharArray() ;
			int i=54;  //point to the insert position directly
			for(int j=0;j<4;j++,i++)
			{
				data[i] = Convert.ToChar(varCount.Substring(j,1));
			}
			CharacterData Obj = new CharacterData(data);
			return Obj; 
		}

		public CharacterData createObservationHeader()
		{
			CharacterData data = new CharacterData("HEADER RECORD*******OBS     HEADER RECORD!!!!!!!000000000000000000000000000000  ");
			return data;
		}


		public CharacterData mf_createPadding(long recordlength)
		{
			int paddinglength = Convert.ToInt32(recordlength%80);
			if(paddinglength != 0)
			{
				paddinglength = 80 - paddinglength;
			}
			return new CharacterData("",paddinglength);
		}

		public Hashtable GetOrderedMetaList(Hashtable metaList)
		{
			Hashtable OrderedMetaDataList = new Hashtable();
			IDictionaryEnumerator myEnumerator = metaList.GetEnumerator();
			int Count = 0;
			while ( myEnumerator.MoveNext())
			{
				OrderedMetaDataList.Add(Count,myEnumerator.Value);
				Count++;
			}	
			return OrderedMetaDataList;
		}

	}
}
