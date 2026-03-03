using System;
using System.IO;

namespace Acceliant.DatabaseExport
{	
	internal class CharacterData
	{
		char[] strArray;
		int length;

		public CharacterData(string inputString)
		{
			strArray = inputString.ToCharArray();
			length = inputString.Length;
		}

		public CharacterData(char[] inputArray)
		{
			strArray = inputArray;
			length = inputArray.Length;
		}

		public CharacterData(char[] inputArray,int plength)
		{
			strArray = new char[plength];
			for(int i=0;i<plength;i++)
			{
				strArray[i] = inputArray[i];
			}	
			length = plength;
		}

		public CharacterData(string inputString,int plength)
		{
			strArray = inputString.ToCharArray();
			length = plength;
		}

        public void Init(string inputString, int plength)
        {
            strArray = inputString.ToCharArray();
            length = plength;
        }

		public void setSize(int plength)
		{
			length = plength;
		}   
		
		public char[] getData()
		{
			return strArray;
		}

		public int getSize()
		{
			return length;
		}

		public void writeContents(BinaryWriter wt)
		{
            if (wt == null)
                return;

			if( strArray.Length == length)
			{	
				wt.Write(strArray,0,length);
			}
			else
			{
				char[] resdata = new char[length];
				for (int i =0;i<length;i++)
					resdata[i] = Convert.ToChar(" ");		
				
				for(int i=0;i<strArray.Length;i++)
				{
					resdata[i] = strArray[i];
				}
				wt.Write(resdata,0,length);
			}
		}
	}
}

