using System;
using System.Text; 
using System.IO;

namespace Acceliant.DatabaseExport
{
    [Serializable]
    internal class MetaData
    {
        short ntype; /* VARIABLE TYPE: 1=NUMERIC, 2=CHAR */
        short nhfun; /* HASH OF NNAME (always 0) */
        short nlng; /* LENGTH OF VARIABLE IN OBSERVATION */
        short nvar0; /* VARNUM */
        char[] nname = new char[8];  /* NAME OF VARIABLE */
        char[] nlabel = new char[40]; /* LABEL OF VARIABLE */
        char[] nform = new char[8]; /* NAME OF FORMAT */
        short nfl; /* FORMAT FIELD LENGTH OR 0 */
        short nfd; /* FORMAT NUMBER OF DECIMALS */
        short nfj; /* 0=LEFT JUSTIFICATION, 1=RIGHT JUST */
        char[] nfill = new char[2]; /* (UNUSED, FOR ALIGNMENT AND FUTURE) */
        char[] niform = new char[8]; /* NAME OF INPUT FORMAT */
        short nifl; /* INFORMAT LENGTH ATTRIBUTE */
        short nifd; /* INFORMAT NUMBER OF DECIMALS */
        long npos; /* POSITION OF VALUE IN OBSERVATION */
        char[] rest = new char[52]; /* remaining fields are irrelevant */

        public enum type { NUMERIC = 1, CHARACTER = 2, UNKNOWN = 3 };

        public MetaData()
        {
            init();
        }

        public void init()
        {
            ntype = 1;
            nhfun = 0;
            nlng = 0;
            nvar0 = 1;
           
            for (int i = 0; i < 8; i++)
                nname[i] = Convert.ToChar(" ");
            
            for (int i = 0; i < 40; i++)
                nlabel[i] = Convert.ToChar(" ");
            
            for (int i = 0; i < 8; i++)
                nform[i] = Convert.ToChar(" ");
            
            nfl = 0;
            nfd = 0;
            nfj = 0;

            for (int i = 0; i < 2; i++)
                nfill[i] = Convert.ToChar(" ");
            
            for (int i = 0; i < 8; i++)
                niform[i] = Convert.ToChar(" ");
            
            nifl = 0;
            nifd = 0;
            npos = 0;

            for (int i = 0; i < 52; i++)
                rest[i] = Convert.ToChar(" ");
        }

        public void setName(string name)
        {
            for (int i = 0; i < 8; i++)
                nname[i] = Convert.ToChar(" ");
            int len;
            len = name.Length;
            if (len > 8)
                len = 8;
            for (int i = 0; i < len; i++)
                nname[i] = Convert.ToChar(name.Substring(i, 1));
        }

        public string getName()
        {
            string data = "";
            for (int j = 0; j < 8; j++)
            {
                data = data + Convert.ToString(nname[j]);
            }
            return data;
        }

        public void setType(type datatype)
        {
            ntype = Convert.ToInt16(datatype);
        }

        public short getType()
        {
            return ntype;
        }

        public void setVariableLength(short length)
        {
            nlng = length;
        }

        public short getVariableLength()
        {
            return nlng;
        }

        public void setVariableIndex(short index)
        {
            nvar0 = index;
        }

        public short getVariableIndex()
        {
            return nvar0;
        }

        public void setLabel(string label)
        {
            int len = label.Length;
            if (len > 40)
                len = 40;

            for (int i = 0; i < 40; i++)
                nlabel[i] = Convert.ToChar(" ");

            for (int i = 0; i < len; i++)
                nlabel[i] = Convert.ToChar(label.Substring(i, 1));
        }

        public string getLabel()
        {
            string data = "";
            for (int j = 0; j < 40; j++)
            {
                data = data + Convert.ToString(nlabel[j]);
            }
            return data;
        }

        public void setFormatName(string formatname)
        {
            int len = formatname.Length;
            if (len > 8)
                len = 8;

            for (int i = 0; i < 8; i++)
                nform[i] = Convert.ToChar(" ");

            for (int i = 0; i < len; i++)
                nform[i] = Convert.ToChar(formatname.Substring(i, 1));
        }

        public string getFormatName()
        {
            string data = "";
            for (int j = 0; j < 8; j++)
            {
                data = data + Convert.ToString(nform[j]);
            }
            return data;
        }

        public void setFormatFieldLength(short len)
        {
            nfl = len;
        }

        public short getFormatFieldLength()
        {
            return nfl;
        }

        public void setFormatNumOfDecimals(short num)
        {
            nfd = num;
        }

        public short getFormatNumOfDecimals()
        {
            return nfd;
        }

        public void setJustification(short justification)
        {
            nfj = justification;
        }

        public short getJustification()
        {
            return nfj;
        }

        public void setInputFormatName(string informatname)
        {
            int len = informatname.Length;
            if (len > 8) len = 8;

            for (int i = 0; i < 8; i++)
                niform[i] = Convert.ToChar(" ");

            for (int i = 0; i < len; i++)
                niform[i] = Convert.ToChar(informatname.Substring(i, 1));
        }

        public string getInputFormatName()
        {
            string data = "";
            for (int j = 0; j < 8; j++)
            {
                data = data + Convert.ToString(niform[j]);
            }
            return data;
        }

        public void setInputFormatLength(short informatlen)
        {
            nifl = informatlen;
        }

        public short getInputFormatLength()
        {
            return nifl;
        }

        public void setInputFormatNumOfDecimals(short decimals)
        {
            nifd = decimals;
        }

        public short getInputFormatNumOfDecimals()
        {
            return nifd;
        }

        public void setPositionInObservation(long position)
        {
            npos = position;
        }

        public long getPositionInObservation()
        {
            return npos;
        }

        private short reverseBytes(short src, int size)
        {
            byte[] source = System.BitConverter.GetBytes(src);
            byte[] temp = new byte[2];

            for (int i = (size - 1); i >= 0; i--)
            {
                temp[(size - 1) - i] = source[i];
            }
            short dest = System.BitConverter.ToInt16(temp, 0);
            return dest;
        }

        private long reverseByteslong(long src, int size)
        {
            byte[] source = System.BitConverter.GetBytes(src);
            byte[] temp = new byte[4];

            for (int i = (size - 1); i >= 0; i--)
            {
                temp[(size - 1) - i] = source[i];
            }
            long dest = System.BitConverter.ToInt32(temp, 0);
            return dest;
        }

        public void writeContents(BinaryWriter wt)
        {
            if (wt == null)
                return;

            short r_ntype;
            short r_nhfun;
            short r_nlng;
            short r_nvar0;
            short r_nfl;
            short r_nfd;
            short r_nfj;
            short r_nifl;
            short r_nifd;
            long r_npos;

            r_ntype = reverseBytes(ntype, 2);
            r_nhfun = reverseBytes(nhfun, 2);
            r_nlng = reverseBytes(nlng, 2);
            r_nvar0 = reverseBytes(nvar0, 2);
            r_nfl = reverseBytes(nfl, 2);
            r_nfd = reverseBytes(nfd, 2);
            r_nfj = reverseBytes(nfj, 2);
            r_nifl = reverseBytes(nifl, 2);
            r_nifd = reverseBytes(nifd, 2);
            r_npos = reverseByteslong(npos, 4);
            wt.Write(System.BitConverter.GetBytes(r_ntype), 0, 2);
            wt.Write(System.BitConverter.GetBytes(r_nhfun), 0, 2);
            wt.Write(System.BitConverter.GetBytes(r_nlng), 0, 2);
            wt.Write(System.BitConverter.GetBytes(r_nvar0), 0, 2);
            wt.Write(nname, 0, 8);
            wt.Write(nlabel, 0, 40);
            wt.Write(nform, 0, 8);
            wt.Write(System.BitConverter.GetBytes(r_nfl), 0, 2);
            wt.Write(System.BitConverter.GetBytes(r_nfd), 0, 2);
            wt.Write(System.BitConverter.GetBytes(r_nfj), 0, 2);
            wt.Write(nfill, 0, 2);
            wt.Write(niform, 0, 8);
            wt.Write(System.BitConverter.GetBytes(r_nifl), 0, 2);
            wt.Write(System.BitConverter.GetBytes(r_nifd), 0, 2);
            wt.Write(System.BitConverter.GetBytes(r_npos), 0, 4);
            wt.Write(rest, 0, 52);
        }
    };
}
