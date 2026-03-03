using System;
using System.Collections.Generic;
using System.Text;

namespace Acceliant.DatabaseExport
{
    internal class DoubleData
    {
        public const int CN_TYPE_NATIVE = 0;
        public const int CN_TYPE_XPORT = 1;
        public const int CN_TYPE_IEEEB = 2;
        public const int CN_TYPE_IEEEL = 3;

        static void Reverse(byte[] pbytArr, int pintLen)
        {
            int i, j;
            byte save;
            /*static*/
            int one = 1;

            ////#if !defined(BIG_ENDIAN) && !defined(LITTLE_ENDIAN)
            byte[] bytOne = BitConverter.GetBytes(one);
            if (bytOne[bytOne.Length - 1] == 1) //sizeof(one)
                return;
            ////#endif

            j = pintLen / 2;
            for (i = 0; i < j; i++)
            {
                save = pbytArr[i];
                pbytArr[i] = pbytArr[pintLen - i - 1];
                pbytArr[pintLen - i - 1] = save;
            }
        }

        /* int GetNativeType() -  Tries to identify the native format type. */
        static int GetNativeType()
        {
            byte[,] float_reps = {{ 0x41, 0x10, 0, 0, 0, 0, 0, 0 }, 
                                  { 0x3f, 0xf0, 0, 0, 0, 0, 0, 0 }, 
                                  { 0, 0, 0, 0, 0, 0, 0xf0, 0x3f }};
            double one = 1.00;
            byte[] byeArr = BitConverter.GetBytes(one);
            bool blnFound = false;
            for (int i = 0; i < 3; i++)
            {
                for (int j = 0; j < 8; j++)
                {
                    blnFound = (float_reps[i, j] == byeArr[j]);
                    if (blnFound == false)
                        break;
                }

                if (blnFound)
                    return (i + 1);
            }
            return (-1);
        }

        static void MemSet(byte[] pbytArr, byte val, int size)
        {
            for (int idx = 0; idx < size; idx++)
                pbytArr[idx] = val;
        }

        static void MemoryCopy(byte[] bytArrDst, int idxDstStart, byte[] bytArrSrc, int idxSrcStart, int size)
        {
            for (int idx = 0; idx < size; idx++)
            {
                bytArrDst[idxDstStart] = bytArrSrc[idxSrcStart];
                idxDstStart++;
                idxSrcStart++;
            }
        }

        /**
        Ieee2Xpt
        converts IEEE to transport
        rc = Ieee2Xpt(to_ieee,p_data)
        */
        static void Ieee2Xpt(byte[] pbytIeee, byte[] pbytXpt)
        {
            int shift;
            byte misschar = 0;
            int ieee_exp = 0;
            uint xport1, xport2;
            uint ieee1 = 0; //unsigned long => ulong 000
            int intSizeOfULong = 4;
            uint ieee2 = 0;
            byte[] ieee8 = new byte[8];

            pbytIeee.CopyTo(ieee8, 0);

            {
                byte[] byeieee1 = BitConverter.GetBytes(ieee1);
                byte[] byeieee2 = BitConverter.GetBytes(ieee2);
                MemoryCopy(byeieee1, intSizeOfULong - 4, ieee8, 0, 4);
                Reverse(byeieee1, intSizeOfULong);
                MemoryCopy(byeieee2, intSizeOfULong - 4, ieee8, 4, 4);
                Reverse(byeieee2, intSizeOfULong);
                ieee1 = BitConverter.ToUInt32(byeieee1, 0);
                ieee2 = BitConverter.ToUInt32(byeieee2, 0);
            }

            MemSet(pbytXpt, 0, 8);
            if (ieee8[0] == 0xff && ieee8[1] == 0xff)
            {
                misschar = (byte)~ieee8[2];
                if (misschar == 0xd2)
                    pbytXpt[0] = 0x6d;
                else
                    pbytXpt[0] = misschar;
                return;
            }

            xport1 = ieee1 & 0x000fffff;
            bool doret = true;
            if ((0 == (xport2 = ieee2)) && ieee1 == 0)
            {
                ieee_exp = 0;
                doret = false; // goto doret;
            }

            if (doret == true)
            {
                shift = (int)(ieee_exp = (int)(((ieee1 >> 16) & 0x7ff0) >> 4) - 1023) & 3;
                xport1 |= 0x00100000;
                if (shift != 0)
                {
                    xport1 = (xport1 << shift) | ((byte)(((ieee2 >> 24) & 0xe0) >> (5 + (3 - shift))));
                    xport2 <<= shift;
                }

                int iii = ((((ieee_exp >> 2) + 65) | (int)((ieee1 >> 24) & 128)) << 24);
                xport1 = xport1 | (uint)iii;
            }

            if (-260 <= ieee_exp && ieee_exp <= 248)
            {
                byte[] bytArrxport1 = BitConverter.GetBytes(xport1);
                Reverse(bytArrxport1, intSizeOfULong);
                MemoryCopy(pbytXpt, 0, bytArrxport1, intSizeOfULong - 4, 4);
                byte[] bytArrxport2 = BitConverter.GetBytes(xport2);
                Reverse(bytArrxport2, intSizeOfULong);
                MemoryCopy(pbytXpt, 4, bytArrxport2, intSizeOfULong - 4, 4);
                return;
            }
            MemSet(pbytXpt, 0xff, 8);
            if (ieee_exp > 248)
                pbytXpt[0] = 127;
            return;
        }

        // converts a native double to IBM mainframe floating-point numbers and stored in 8 bytes.
        // on success returns 0 othersize non-zero.
        static int ConvertIeeXpt(double? pdblFrom, out double pdblTo)
        {
            byte[] lbytTo = new byte[8];
            pdblTo = 0;
            if (pdblFrom == null || pdblFrom.HasValue != true)
            {
                MemSet(lbytTo, 0, 8);
                lbytTo[0] = 0x2e;
                pdblTo = BitConverter.ToDouble(lbytTo, 0);
                return 0;
            }

            byte[] lbytArrTemp = new byte[8];
            byte[] lbytArrFrom = BitConverter.GetBytes(pdblFrom.Value);

            int FromType = GetNativeType();
            int ToType = CN_TYPE_XPORT;

            switch (FromType)
            {
                case CN_TYPE_IEEEL:
                    if (ToType == CN_TYPE_IEEEL)
                        break;
                    //reverse the string
                    for (int i = 7; i >= 0; i--)
                    {
                        lbytArrTemp[7 - i] = lbytArrFrom[i]; //This changes the IEEEL fromat lbytTo IEEEB format
                    }
                    lbytArrFrom = lbytArrTemp;
                    FromType = CN_TYPE_IEEEB; //mark the lbytArrFrom type as IEEEB
                    break;
                case CN_TYPE_XPORT:
                case CN_TYPE_IEEEB:
                    break;
                default:
                    return -1;
            }

            switch (ToType)
            {
                case CN_TYPE_XPORT:
                case CN_TYPE_IEEEB:
                case CN_TYPE_IEEEL:
                    break;
                default:
                    return -2;
            }

            if (FromType == ToType)
            {
                lbytArrFrom.CopyTo(lbytTo, 0);
                pdblTo = BitConverter.ToDouble(lbytTo, 0);
                return 0;
            }

            switch (FromType)
            {
                case CN_TYPE_IEEEB:
                    if (ToType == CN_TYPE_XPORT)
                        Ieee2Xpt(lbytArrFrom, lbytTo);
                    else
                        lbytArrFrom.CopyTo(lbytTo, 0);
                    break;
                case CN_TYPE_XPORT:
                    //xpt2ieee(lbytArrFrom, lbytTo);
                    break;
            }

            if (ToType == CN_TYPE_IEEEL)
            {
                lbytTo.CopyTo(lbytArrTemp, 0);
                for (int i = 7; i >= 0; i--)
                {
                    lbytTo[7 - i] = lbytArrTemp[i];
                }
            }
            pdblTo = BitConverter.ToDouble(lbytTo, 0);
            return 0;
        }
    }
}
