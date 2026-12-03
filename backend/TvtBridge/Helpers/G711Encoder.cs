using System;

namespace TvtBridge.Helpers
{
    public static class G711Encoder
    {
        private const int SIGN_BIT = 0x80;
        private const int QUANT_MASK = 0xf;
        private const int SEG_SHIFT = 4;
        private const int SEG_MASK = 0x70;

        private static readonly short[] seg_end = { 0xFF, 0x1FF, 0x3FF, 0x7FF, 0xFFF, 0x1FFF, 0x3FFF, 0x7FFF };

        public static byte LinearToALaw(short pcm_val)
        {
            int mask = pcm_val < 0 ? 0x55 : 0xD5;
            if (pcm_val < 0) pcm_val = (short)-pcm_val;

            int seg = Search(pcm_val, seg_end, 8);
            if (seg >= 8) return (byte)(0x7F ^ mask);

            int aval = seg << SEG_SHIFT;
            if (seg < 2) aval |= (pcm_val >> 4) & QUANT_MASK;
            else aval |= (pcm_val >> (seg + 3)) & QUANT_MASK;

            return (byte)(aval ^ mask);
        }

        public static byte LinearToULaw(short pcm_val)
        {
            const int BIAS = 0x84;
            int mask = pcm_val < 0 ? 0x7F : 0xFF;
            if (pcm_val < 0) pcm_val = (short)-pcm_val;

            pcm_val = (short)(pcm_val + BIAS);
            if (pcm_val > 0x7FFF) pcm_val = 0x7FFF;

            int seg = Search(pcm_val, seg_end, 8);
            if (seg >= 8) return (byte)(0x7F ^ mask);

            int uval = (seg << 4) | ((pcm_val >> (seg + 3)) & 0xF);
            return (byte)(uval ^ mask);
        }

        private static int Search(int val, short[] table, int size)
        {
            for (int i = 0; i < size; i++)
            {
                if (val <= table[i]) return i;
            }
            return size;
        }

        public static byte[] EncodeALaw(short[] pcmData)
        {
            byte[] encoded = new byte[pcmData.Length];
            for (int i = 0; i < pcmData.Length; i++)
            {
                encoded[i] = LinearToALaw(pcmData[i]);
            }
            return encoded;
        }

        public static byte[] EncodeULaw(short[] pcmData)
        {
            byte[] encoded = new byte[pcmData.Length];
            for (int i = 0; i < pcmData.Length; i++)
            {
                encoded[i] = LinearToULaw(pcmData[i]);
            }
            return encoded;
        }
    }
}
