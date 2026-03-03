using System;
using System.IO;
//using ExportMailRCW;  

namespace Acceliant.DatabaseExport
{	
	internal class NumericData
	{
		enum NUMTYPE{SHORT = 1,LONG = 2,FLOAT = 3,DOUBLE = 4,NULLDATA = 5};
		struct data 
		{
			public short sdata;
			public long ldata;
			public float fdata;
			public double ddata;
		}

		data _data;
		NUMTYPE type;

        public void Init()
        {
            this.type = NUMTYPE.NULLDATA;
        }

        public void Init(double pddata)
        {
            this._data.ddata = pddata;
            this.type = NUMTYPE.DOUBLE;
        }

		public NumericData()
		{
			this.type = NUMTYPE.NULLDATA;			
		}
		
		public NumericData(short pdata)
		{
			this._data.sdata = pdata;
			this.type = NUMTYPE.SHORT;			
		}

		public NumericData(long pldata)
		{
			this._data.ldata = pldata;
			this.type = NUMTYPE.LONG;
		}

		public NumericData(float pfdata)
		{
			this._data.fdata = pfdata;
			this.type = NUMTYPE.FLOAT;
		}

		public NumericData(double pddata)
		{
			this._data.ddata = pddata;
			this.type = NUMTYPE.DOUBLE;
		}

		public int getSize()
		{
            int length = 0;
			switch(type)
			{
				case NUMTYPE.SHORT:
					length = 2;
					break;
				case NUMTYPE.LONG:
					length = 4;
					break;
				case NUMTYPE.FLOAT:
					length = 4;
					break;
				case NUMTYPE.DOUBLE:
					length = 8;
					break;
				case NUMTYPE.NULLDATA: 
					length = 8;
					break;
			}
			return length;
		}

		public void WriteContents(BinaryWriter wt)
		{
            if (wt == null)
                return;

			switch(type)
			{
				case NUMTYPE.SHORT:			
					wt.Write(System.BitConverter.GetBytes(_data.sdata),0,this.getSize());
					break;
				case NUMTYPE.LONG:			
					wt.Write(System.BitConverter.GetBytes(_data.ldata),0,this.getSize());
					break;
				case NUMTYPE.FLOAT:			
					wt.Write(System.BitConverter.GetBytes(_data.fdata),0,this.getSize());
					break;
				case NUMTYPE.DOUBLE:					
					double output = _data.ddata;		
					wt.Write(System.BitConverter.GetBytes(output),0,this.getSize());
					break;
				case NUMTYPE.NULLDATA:
                    //BugIDE1832 - Default Value is coming for NULL Integer Fields and NULL Date Fields.
                    //bvelu, May 10,2017.
                    var arr = new byte[8];
                    arr[0] = 0x2e;
                    for (int i = 1; i < arr.Length; i++)
                    {
                        arr[i] = 0x00;
                    }
                    double value = BitConverter.ToDouble(arr, 0);
                    wt.Write(System.BitConverter.GetBytes(value), 0, this.getSize());
                    break;
			}
		}  
	}
}






