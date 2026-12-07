using System.Dynamic;
using System.Text;

namespace Part_1
{
    internal class Program
    {
        private static List<List<string>> _instructions;
        static void Main(string[] args)
        {
            string puzzleInput = "NTB is +122,+9 from GDT\r\nMQNJ is +93,+239 from MQNCHW\r\nTMN is +72,-45 from JJDMVT\r\nVDWH is between QJC and NR\r\nTCNB is +43,-400 from JMNW\r\nJHJB is between FFVCN and CD\r\nVB is between MDDNF and DM\r\nHNG is -90,+57 from HBNQ\r\nFFQSR is at 16396,15785\r\nWSBCSG is +267,-81 from BNRSK\r\nNBCMK is at 16250,15800\r\nQDFK is between VRV and MBGF\r\nHQ is at 16286,14946\r\nFRDDM is -27,-178 from MJRQK\r\nJVBFD is between HK and WGSGDH\r\nFVJ is -343,+35 from MVPN\r\nWKP is between TGB and TSTQM\r\nDJB is -21,-15 from PM\r\nQSB is between HBJBHH and QG\r\nBM is between JNFQVB and BHFWGP\r\nVNQ is between B and GNN\r\nQHCN is -206,-74 from VVD\r\nDKTDCM is at 16789,15017\r\nSRPT is between SQDQQ and PQVKCG\r\nGFMD is at 16315,16128\r\nSDVH is between NPCT and QSR\r\nBRMVMF is at 16513,15113\r\nJWJGD is at 15623,15701\r\nJM is between QKJRR and CVNH\r\nNMKDG is +74,+3 from QJ\r\nBQ is -75,+15 from STSM\r\nRW is -36,-74 from PSNR\r\nVNMSCP is at 15378,15541\r\nJBNJNH is between KDM and WHKS\r\nCTN is between TJ and HTM\r\nRDTF is at 16723,15404\r\nGGVQVC is between KHKVPB and GDHHF\r\nFBPD is +255,+164 from DQCFR\r\nGDMDCB is between NG and RTM\r\nCW is -52,+119 from DVCJ\r\nDPNJ is at 16889,15232\r\nFW is at 15783,14628\r\nVRVVPT is +281,+143 from QSNN\r\nVF is between FNFGWV and SHPW\r\nMVJN is +92,-1 from RNTM\r\nMDFQDN is at 16469,15853\r\nHVMGVD is +120,-39 from JJFNH\r\nBVD is between RRC and SRGDS\r\nPGB is at 15842,14418\r\nDBBBDM is -180,-95 from BNPPMK\r\nFBRMG is between TTVQ and BDNN\r\nSRPT is between SQDQQ and VQNT\r\nQS is between QJQCQ and DBWPJD\r\nHHBMNF is between HGCMMT and DRQ\r\nBBK is between KFJ and JCMG\r\nDBBBDM is -263,+42 from RKNT\r\nNCJ is -97,-14 from KJSMWQ\r\nFQR is +13,+197 from TTKQHH\r\nJJDMVT is between HD and BFC\r\nTBRW is -218,+87 from MWRPP\r\nHCRHWD is -73,-382 from BJB\r\nGNN is between SQGHSW and WVWSPJ\r\nWBBPGJ is between DQN and JJFNH\r\nHPPRVR is +192,+196 from KWHWGV\r\nPPCJQW is between WGSGDH and RBMGP\r\nTFDDM is between FJVVCW and GFMD\r\nWHW is between GK and CHBKN\r\nNNPH is between P and K\r\nHHVCSR is +267,-24 from GPNGC\r\nPQVKCG is -212,-79 from FMBPQK\r\nVNMSCP is between JQHFTK and CSHHQN\r\nVCPNJQ is at 16284,15170\r\nHRHPN is at 17502,14706\r\nTVMNCQ is between DSQQ and FMFDSB\r\nKC is between WDP and PJQ\r\nCBW is at 15897,14832\r\nMBQB is between GMC and TDHCJ\r\nDDDFN is -179,+165 from KRDMM\r\nGQJN is between FMNV and NTPNR\r\nSF is -192,+48 from KHTW\r\nFJPHGR is +179,-122 from FG\r\nSBHMQD is +165,-237 from QVDV\r\nCNGM is -198,+267 from HK\r\nSDNQS is between RD and FT\r\nWRBKP is +111,-74 from FQRKSV\r\nRT is between CCR and SKDSQV\r\nRFDRW is between CD and FFVCN\r\nBVCGCD is +64,+254 from RW\r\nPS is -235,-6 from QKP\r\nNHRVW is between F and V\r\nCV is at 16526,15618\r\nDGT is between NRGBCG and HSQC\r\nRMDWF is -1,+294 from SMKBPN\r\nKRBMG is -11,+193 from HFWB\r\nGGVQVC is between GDHHF and BPW\r\nCHQ is between NT and TWCNVD\r\nBMD is +95,-87 from WRFMT\r\nFDVM is -113,-56 from VP\r\nBQWS is +211,-108 from QPKMPR\r\nBVWSWM is +35,+38 from WRJCS\r\nSRGDS is between QFG and RHPNTC\r\nJVDCR is +15,-226 from SGD\r\nMN is between CWRTMV and DQJ\r\nRSKV is between BSHGWW and DHSH\r\nVRFHR is between NBJ and GWDG\r\nNJ is at 16148,16647\r\nDTBM is between M and PCPKVT\r\nBVBPRM is at 16082,16273\r\nWDP is at 15070,14089\r\nCH is +124,+154 from MSGFBQ\r\nPDBG is -51,-209 from JJGRF\r\nQWQV is between H and BVCGCD\r\nCH is +49,+202 from WHMVBK\r\nPKSH is between JQ and DSC\r\nFMK is +111,-341 from FSSTN\r\nPDND is at 16826,15492\r\nNPCT is +94,+89 from TCRB\r\nVGFJSW is between CWF and TKFJ\r\nVQ is between JGCB and KWHTS\r\nKFHQ is between DVCJ and CRPJC\r\nTMN is between NNQ and FRFTJK\r\nMQNCHW is between BWD and GQBJW\r\nNQHVPR is at 16273,15146\r\nFVFJS is +284,+426 from QDMG\r\nTNQWFB is between TWWRJB and BWK\r\nSVDM is -114,-403 from PMNSBD\r\nQS is at 15535,16049\r\nMDDNF is +29,+191 from FFPJV\r\nHNTS is between SMCH and TBM\r\nHGCPG is between SRCT and WR\r\nKK is -12,+178 from VNCQ\r\nHDSFBM is -51,-209 from JJGRF\r\nNJPMB is +129,+266 from VNHRR\r\nQMSWPC is between FB and DNJQJ\r\nQSJF is -159,+35 from FQSKC\r\nCBRWQ is between GT and RDGV\r\nS is -241,+71 from BKN\r\nPWP is +23,+79 from X\r\nWHKS is -134,+81 from MFS\r\nTKHCK is between FQRKSV and CDWPCK\r\nBQC is -97,+205 from SV\r\nPWCD is at 15891,15953\r\nMWN is -198,+9 from NTK\r\nKDVFWB is at 15892,15353\r\nPTBDJW is between FMK and MGJK\r\nRDHCW is -320,+227 from BFGQC\r\nMVPN is between FDJQS and HTNFT\r\nKBKRKV is -151,-41 from CQNRDR\r\nQPKMPR is between NT and TWCNVD\r\nQRGTK is at 16921,16368\r\nRGFCQC is between HQNQC and PGQBWP\r\nHFCQS is -19,-151 from NCDC\r\nQJBW is -133,-210 from RCPV\r\nDVD is +10,+306 from FWNH\r\nDKS is -255,-152 from RBMGP\r\nJQS is between THG and TW\r\nHWGFGB is +122,-156 from KWHTS\r\nCWS is at 17599,14615\r\nBGW is at 16206,15645\r\nCDBCP is -56,+9 from JVD\r\nTCNB is -257,+88 from FGWQTG\r\nGSQW is between HPDFSS and CHQ\r\nHGCPG is between CBW and RGFCQC\r\nCQTGB is -17,+27 from RPBCV\r\nWFWH is at 16249,15738\r\nRBTRJP is between QKJRR and QDHTJW\r\nW is at 16480,14944\r\nVQGSVM is between SD and N\r\nFJNRC is between HDSFBM and DSVM\r\nVQDBDD is +145,+346 from GMPHK\r\nGQBJW is between DJB and FTS\r\nQFHRCJ is between FGTN and MFHRFQ\r\nQRM is at 16394,15126\r\nDFWTH is +284,-47 from QVDV\r\nTGQ is -189,-133 from FMFBPH\r\nVPVQ is at 16451,15835\r\nMBGF is between MFS and QBCTNK\r\nKQ is -166,-124 from MDFQDN\r\nMW is at 15817,16114\r\nBJ is +47,-139 from BFBQTR\r\nJHJB is +62,+57 from GNSKKM\r\nWJC is -22,+37 from QQ\r\nDBWPJD is at 15536,15908\r\nJJMFNQ is +62,+57 from GNSKKM\r\nQH is between GT and RDGV\r\nKBDBDN is between JPCD and TTKQHH\r\nNTV is +127,+51 from VCS\r\nQT is between JM and HH\r\nCDWPCK is -111,+74 from WSJQWJ\r\nNPCT is +94,+89 from SPDSDN\r\nFJVWG is -158,-181 from CPTSC\r\nDKH is +129,+37 from QKJRR\r\nRT is between FPB and SMB\r\nTBRW is -26,+23 from WHHKVN\r\nNKNHMT is between SVKDDF and MC\r\nMKJ is +26,-197 from FQSKC\r\nBBDQV is at 14924,15102\r\nFPCPV is between DN and GCDW\r\nQBBH is -145,-39 from RDD\r\nCGBMH is +103,+14 from SDQJBJ\r\nTRFQP is -264,+69 from CWHKP\r\nVPW is between PVMC and FFPJV\r\nSGD is -3,-193 from DB\r\nMKJ is +26,-197 from KF\r\nBCQJ is +63,+0 from RM\r\nRHHTS is between WQQSD and KK\r\nVGFJSW is between CWF and JRVGS\r\nFM is -87,+60 from PK\r\nPFTSKT is between TPVJCP and KFSDJ\r\nFTHC is between DWTVPK and PKKW\r\nMTPVF is -78,-422 from FT\r\nMHBC is -138,+28 from JPCNTK\r\nNDWGW is -121,-29 from CF\r\nDPNG is +188,-70 from KJDTKW\r\nGTK is -166,+16 from RJM\r\nCBS is between BQ and NWD\r\nTHJB is +27,+67 from PS\r\nGHQ is between GMGFV and NCBQHK\r\nTVMNCQ is -104,-33 from MFPDR\r\nRJM is at 16158,14420\r\nQQ is +42,-11 from TVF\r\nNBC is +126,-40 from BKFNGM\r\nSS is +187,-164 from HGQDM\r\nGGDHSM is -148,+38 from SJSCV\r\nSKDSQV is -15,-83 from JGB\r\nNKNHMT is between CM and MC\r\nVFJGTH is between NQDRFN and VQGSVM\r\nKHKVPB is between FMFBPH and RBJQBT\r\nHN is between S and WSBCSG\r\nDF is +43,-255 from MRFHKC\r\nKQ is between WDBGK and BFJ\r\nGVH is -284,-426 from GFJCRN\r\nKHBJ is at 16209,16021\r\nTJPJKQ is at 16722,15219\r\nJCHFM is between WRFMT and DKCTS\r\nHPPRVR is between HJHM and BFGQC\r\nBS is between FN and DKH\r\nPMNSBD is -121,-94 from PKJBKV\r\nKDVKK is +115,+64 from QGF\r\nFJMD is +126,-25 from KHTW\r\nGSH is at 16967,15420\r\nJTJF is -128,-102 from RNTVCW\r\nTRG is at 16460,15183\r\nF is between SVDM and PRJ\r\nSQ is between DSQQ and FMFDSB\r\nBS is between FGVD and TGQ\r\nVPJVBF is between QMSWPC and TVJJ\r\nHKS is at 15896,15987\r\nHG is between GN and PWGWT\r\nJ is at 17480,15281\r\nTKHCK is between QJBW and KRBMG\r\nMJRQK is between CV and QRM\r\nGGW is between MTR and CQTGB\r\nDKQCD is at 16059,15048\r\nPKJBKV is at 17222,15445\r\nTMK is at 15899,15879\r\nGWGN is -176,-170 from CG\r\nKF is between HDJH and RFDRW\r\nTMFT is between THG and TW\r\nGMPHK is between FW and VK\r\nVG is between GCMHDB and JJPD\r\nTNWHG is +320,+169 from PCD\r\nFPCPV is +267,-24 from GPNGC\r\nFBRMG is between SMCSFD and TTVQ\r\nSG is between TP and WGJCRM\r\nJNFQVB is between FSC and MW\r\nFNVN is between W and THJB\r\nHNVW is between VRV and TWWRJB\r\nJQ is at 16721,14564\r\nDCVM is at 16421,14269\r\nBPQJGW is -202,-301 from CSNDD\r\nMTWT is at 16283,15687\r\nSN is +130,+182 from PKSH\r\nBVBT is -397,+302 from GSDJD\r\nSHQM is +15,+83 from CCR\r\nFGV is -1,+294 from SMKBPN\r\nGCMHDB is between BV and NDWGW\r\nBTQ is at 16686,15048\r\nFPNPW is between DPNG and MCKSD\r\nMWCDD is -65,-17 from SBHMQD\r\nQVC is -3,-193 from DB\r\nTKFJ is between VBKTHW and BPBSJ\r\nRGRC is between FNFGWV and FGNKFW\r\nVJ is between JPCWDJ and JJ\r\nJR is at 16462,15919\r\nJTM is between SCNK and TJPJKQ\r\nMHV is between MS and VB\r\nNV is +151,-195 from QGTK\r\nRBMGP is between JWWFJM and JMS\r\nHNCTD is between HJ and FPJ\r\nTM is between THS and CSNDD\r\nRH is -76,+14 from RBTRJP\r\nHSQC is -282,+144 from DSMRBN\r\nDMPRN is +171,+59 from MCWRRH\r\nHVMGVD is +120,-39 from NHWWC\r\nTV is between JVBFD and CDRPT\r\nJVRPQT is +206,+112 from NGDG\r\nQFRR is +174,+75 from DKS\r\nCTFB is +139,-277 from BKFVR\r\nMS is -198,+9 from NTK\r\nJRVGS is between HGQDM and CBG\r\nPFJT is between RKFT and TFRSKD\r\nRDFDDK is -172,+178 from DKWG\r\nPQWJKJ is +52,+200 from MBDD\r\nCWPQ is -250,-58 from VNQ\r\nDKCM is between MVBN and DMQDQ\r\nRBJQBT is +189,+133 from FGVD\r\nMN is at 16817,15417\r\nPNJRST is +104,-19 from BFJ\r\nVBD is between VKWJKF and GRRR\r\nMFM is between BPMD and TSV\r\nNV is +13,-183 from SNB\r\nQGF is at 15770,14816\r\nMDP is between HWKJ and QPGWFF\r\nVD is at 16133,15744\r\nVCPNJQ is between MDP and KTST\r\nTFRSKD is between WMSQFF and FSSCC\r\nSDV is between RJH and DFDFRS\r\nGQJN is between GHPQNT and GDT\r\nQDMG is between WHKTK and MRMTNC\r\nTWPQRR is +29,+134 from HBJBHH\r\nTNWHG is +320,+169 from KJKFMN\r\nGSD is +92,+203 from WR\r\nWTRMQ is at 15720,14732\r\nDQ is -87,+309 from VQ\r\nSBWHP is between QQ and JNSSHQ\r\nDVD is between RWMPN and HPPNB\r\nRDTV is between KHJDBN and SMNHM\r\nWDBGK is -104,+19 from KKCCQ\r\nVBFKB is at 16230,14602\r\nTJBWW is between PDD and PDND\r\nQBCTNK is +134,-81 from KDM\r\nQSB is +251,-77 from TSR\r\nVCS is -174,+138 from HWJT\r\nJVDD is +133,+317 from MKP\r\nCCN is +4,-17 from NJPMB\r\nRCPV is between NTB and WMSQFF\r\nMFT is at 16087,13779\r\nDFWTH is +284,-47 from DWTVPK\r\nDVT is +308,-38 from DHDN\r\nQSRW is between GN and PWGWT\r\nHC is -118,+116 from CKSPDR\r\nJCHFM is between DKCTS and GGW\r\nFPCPV is between MCWRRH and TGM\r\nFJRNS is between CWHKP and FCB\r\nWG is between KBDBDN and HWTJG\r\nMTWT is +129,+266 from VNHRR\r\nHWTJG is +181,+163 from PCVM\r\nKFQTS is -138,-240 from QRGTK\r\nSQCN is -71,-120 from PT\r\nNCJ is between CW and BFR\r\nKBKRKV is -151,-41 from FHVB\r\nJVP is between DMQDQ and MVBN\r\nTPVJCP is at 15563,15824\r\nHD is +150,+45 from CHBKN\r\nDJCND is between TTKQHH and FBPD\r\nHC is -68,+2 from TDPV\r\nV is +213,-146 from RFSFHQ\r\nPWP is between BJ and HWTJG\r\nTBM is between WRBKP and WSJQWJ\r\nRDTV is between CWB and KHJDBN\r\nRHDSM is +49,+202 from WHMVBK\r\nCG is between FTS and DJB\r\nNQSPD is at 16560,15256\r\nGWGN is -176,-170 from BSWFBM\r\nVG is between JJPD and CVPKWQ\r\nRC is between CDBCP and DT\r\nSVKDDF is +210,+249 from CRSCRD\r\nVJ is between WFJDCJ and JJ\r\nGB is +263,-16 from BTQ\r\nRGRC is between FGNKFW and HJHRSH\r\nK is at 16053,15441\r\nHQ is between VBKTHW and BPBSJ\r\nVV is at 15777,13435\r\nBJSG is -110,+170 from RN\r\nCPTSC is between BJWJPB and VFRFR\r\nKFQTS is between PRWQW and TVF\r\nSQCN is -71,-120 from VGSM\r\nWJF is between JNV and TMFV\r\nBKN is at 16812,15661\r\nFJBRK is +163,+35 from NSPGF\r\nMHBC is at 16295,15244\r\nFCPH is between FMK and MGJK\r\nVSBWG is +25,+90 from HJ\r\nJQRNMS is at 16085,14899\r\nHVJTV is between QQSQ and CFFNGF\r\nRWMPN is -212,+187 from FRFTJK\r\nTMFT is between KH and MQ\r\nSBGQFM is +75,-15 from NWD\r\nCNV is between KWVTS and CWN\r\nTS is between SHRGTM and NFDQ\r\nJQRN is between Q and KBG\r\nQF is -155,+12 from HNNCGD\r\nCBRWQ is at 15668,14901\r\nDCBRP is between SDVH and DKWG\r\nFJVWG is -158,-181 from RHDSM\r\nPRWQW is -42,+11 from JNSSHQ\r\nGSQW is between HPDFSS and MCM\r\nFVHK is between TFFW and TRG\r\nBFT is at 15921,15410\r\nGTVG is between VBWRHD and KTW\r\nT is +186,-139 from CTN\r\nTDGRB is between RJQ and VF\r\nVN is between JSTF and DWPTMG\r\nDQHV is at 16680,14680\r\nBNTS is between BTQ and TVKKW\r\nHQNPG is at 17130,14958\r\nCKSPDR is -181,+122 from MJKPQ\r\nPCD is -179,-33 from GGDHSM\r\nHQCWS is between FTPFM and QCHRMB\r\nGQQ is at 16052,15522\r\nSQGHSW is between RSKV and QBBH\r\nSG is +62,+34 from WMVN\r\nBQWS is +211,-108 from FRPDN\r\nRH is -76,+14 from CNVNNR\r\nJGB is between FWKM and QVWTF\r\nKVW is between BBK and GBCSB\r\nGQFVMH is +49,+61 from NFP\r\nCGBMH is +103,+14 from TVKWW\r\nHNVW is between VRV and FR\r\nFMTKW is at 14766,13962\r\nPT is between CKBNBQ and HFCQS\r\nTVKKW is +142,+130 from KVPVWN\r\nPNWGN is at 16869,15365\r\nB is +48,-26 from HN\r\nTJ is -39,+325 from JGN\r\nTS is +284,+199 from QVPN\r\nBWD is between PFTSKT and BDNN\r\nGSD is between MFGH and MJNDBM\r\nRD is +78,+422 from NDWWDN\r\nQSPMMC is between VW and MFT\r\nVSBWG is +25,+90 from QJWDPM\r\nDHSH is at 16932,15343\r\nWDP is between MVDBBD and FMTKW\r\nMD is between BKFNGM and MFTJBC\r\nBVSRRR is between TDHCJ and GMC\r\nPGB is between VKWJKF and GRRR\r\nBSWFBM is -269,-19 from NCCBWT\r\nNTN is -46,+240 from HNG\r\nDGT is between FHN and FF\r\nNFKN is between TSV and SMCSFD\r\nGHBF is between SRQ and FBPD\r\nVVHGPQ is -225,-209 from FRPDN\r\nH is between CQHSVQ and C\r\nTV is between CDRPT and VPJVBF\r\nQPGWFF is -153,-46 from NW\r\nN is between VD and TFDDM\r\nFMMDWH is between VSVKD and CKWV\r\nSBWHP is +88,+13 from MH\r\nRT is -135,-119 from SMNDB\r\nWFWH is between KJKFMN and NBCMK\r\nNRD is between GVR and WBVK\r\nGTDSK is at 15911,14810\r\nNBVQ is between NTN and SDQJBJ\r\nNDV is between HMMH and CH\r\nCHBVBP is +305,-147 from VV\r\nQPMGF is +260,-74 from BVBT\r\nVP is between JQHFTK and CSHHQN\r\nWWWJ is +10,+306 from FWNH\r\nTP is -3,-101 from MFTJBC\r\nNCN is between CKRV and GMGFV\r\nVCF is +74,+3 from QJ\r\nJGN is between KDVFWB and VQDBDD\r\nGBCSB is at 15939,14671\r\nQSJF is -159,+35 from WTPG\r\nCTFB is +139,-277 from GVQ\r\nPCJQWC is -45,-89 from WCC\r\nCNCM is +252,-137 from MWMG\r\nNCN is -263,+42 from RKNT\r\nNTV is between GMS and FM\r\nPFTGJM is at 16282,15831\r\nVDWH is between HDSFBM and QJC\r\nPWKFGJ is -2,-24 from JWJGD\r\nCKWV is at 15840,15679\r\nJWWFJM is between WNF and QGTCJ\r\nQT is between JM and RC\r\nHST is between HDNKV and FJPHGR\r\nQWTTS is between BFG and FGFNW\r\nFJBRK is between NHWWGN and HWQ\r\nBNJT is between JTJF and SSSJGH\r\nG is between GBRP and GTVG\r\nCKPJQ is between VFRFR and BJWJPB\r\nRRJRK is at 16039,15770\r\nSV is between KKCCQ and PNJRST\r\nNCN is at 15631,15828\r\nTDPV is between DRQ and HGCMMT\r\nGDMDCB is between JKPRG and RTM\r\nHJHRSH is between TRFQP and HQNQC\r\nWM is -180,-95 from BNPPMK\r\nWBBPGJ is between MVRP and DQN\r\nCHBVBP is +305,-147 from PQWJKJ\r\nKR is -165,+78 from SSD\r\nDKS is between RPDKCK and SFPTP\r\nJMNW is between MK and SR\r\nKMC is between KR and DQ\r\nMCM is between PNVMJB and QJQCQ\r\nSMQCDG is between FDJQS and RJQ\r\nGQR is between GMFGK and GSTF\r\nDT is +37,+228 from KCJQPT\r\nTWRPR is between RHPNTC and QFG\r\nVCF is between QPJ and VPDP\r\nRQ is between BHR and GSH\r\nGGBW is +107,-22 from TMFV\r\nTBM is between JHVRF and SMQCDG\r\nBNRSK is +18,-3 from CWVGM\r\nR is between PDDP and CWPQ\r\nBSQ is between BWK and NHNWV\r\nCNV is at 15578,15661\r\nGHQ is between GHBF and GMGFV\r\nPDD is at 17126,15514\r\nJSTF is +16,+308 from CWS\r\nCN is +86,-155 from MBRP\r\nJMR is -63,-0 from SMKDJ\r\nJGCB is -122,+156 from DGDG\r\nFCPH is between NTPNR and FMNV\r\nPRJ is at 16485,15106\r\nJCQ is -131,+180 from FHMPC\r\nRJH is +117,-133 from SFPTP\r\nWG is +284,+199 from QVPN\r\nD is -50,-112 from WB\r\nRKTVJ is between KGTRF and SHPW\r\nHNCTD is between SH and FPJ\r\nTSTQM is between MGH and VPVQ\r\nHCRHWD is between CKSPDR and GGBW\r\nRDD is +177,+21 from HQNPG\r\nFJVVCW is between NS and FFQSR\r\nWM is -44,-120 from FVGNS\r\nQH is between HBPP and WNVB\r\nCNVNNR is -212,-79 from FMBPQK\r\nNFF is at 17068,14858\r\nNQVH is +56,-47 from GJS\r\nGMTGV is +413,-217 from CWB\r\nPFJT is between TFRSKD and VPW\r\nPPSG is at 16211,15247\r\nMT is at 17147,15272\r\nKBG is -195,+99 from WBC\r\nGWDG is at 16266,15650\r\nFPNPW is between BPQJGW and JNW\r\nGCDW is -110,+170 from RN\r\nMSF is between PJQ and RJ\r\nCB is between HMQSVW and RJ\r\nTH is between CR and MPK\r\nSH is between CM and HG\r\nCBSBV is +331,-2 from PCJQWC\r\nSDHB is -308,+38 from GHC\r\nNDV is between BD and HMMH\r\nQF is between BG and GQ\r\nJQSFD is between NQVH and PMGMQP\r\nDSC is between DQCFR and JVHRMB\r\nNHNWV is -298,-73 from WNVB\r\nMVJN is +92,-1 from JR\r\nHBPP is +298,+73 from BWK\r\nHFWB is between TVHFF and NFM\r\nTBRW is -26,+23 from SGJFK\r\nHPPRVR is -136,+141 from HDJH\r\nTVCCDV is at 16556,15961\r\nRNTM is between HH and MH\r\nDMTFW is at 16070,15777\r\nBV is between NCDC and BCCDBK\r\nPWKFGJ is -2,-24 from KWVTS\r\nTWWRJB is +37,+228 from KCJQPT\r\nFQR is +13,+197 from KSBF\r\nQVC is between VWSDG and PC\r\nQVWTF is between DPSMTV and RMDWF\r\nMVRP is -14,-77 from VVHGPQ\r\nFPTSMC is between WG and CDBCP\r\nFJRNS is -291,+126 from PNWGN\r\nQC is -305,-23 from TJBWW\r\nHNTS is between KPCGH and SMCH\r\nQQSQ is at 16193,14903\r\nRKTVJ is between KGTRF and JQSFD\r\nHDNKV is -132,-31 from NHRVW\r\nMGHJQ is -56,+47 from PMGMQP\r\nBPRWG is between DHDN and SDHB\r\nRTBTFK is between FVFJS and GFJCRN\r\nFVHK is between TFFW and MDD\r\nQSPMMC is between VW and NMKDG\r\nMPB is +352,+99 from QSBS\r\nMKP is between CNGM and QHCN\r\nNTCJKS is +261,+283 from FKKP\r\nSDV is between DVT and GHC\r\nVPRDN is between WTPG and CWM\r\nNG is between BP and RPBCV\r\nNFDQ is -50,+213 from FFWP\r\nJPCWDJ is +138,+135 from BPRWG\r\nKRDMM is +19,+99 from KFHQ\r\nWCC is -269,-19 from NCCBWT\r\nRN is between RPDKCK and SNN\r\nFVJ is -343,+35 from KWD\r\nFTHC is between WMSFB and PKKW\r\nMJNDBM is between HBJBHH and QG\r\nJTM is between SCNK and NMB\r\nMNP is -121,-29 from CF\r\nDDDFN is -179,+165 from NR\r\nRTBTFK is at 15939,16019\r\nVWSDG is between TVHFF and NFM\r\nFGJW is at 17002,15128\r\nPVRWMV is between CJFC and PCQGKG\r\nGV is between DPNJ and QC\r\nMNHW is between TPVJCP and FVGNS\r\nWRP is -206,-112 from QFMT\r\nGPTH is +177,-179 from NPQKK\r\nFGFNW is -233,+250 from TVGK\r\nMD is between GVH and QDMG\r\nHMT is +141,-17 from WMSFB\r\nRHHTS is between BG and GQ\r\nPDDP is between D and RRJRK\r\nBFBQTR is between GVQ and MNSJHG\r\nKTW is between BFT and HVJTV\r\nCFFNGF is at 15809,15125\r\nTB is between CJFC and PCQGKG\r\nPVMC is -29,-191 from DM\r\nFTPFM is -201,-114 from BVBPRM\r\nVSVKD is between RM and JMR\r\nSD is between GQQ and BW\r\nMFPDR is at 16127,16016\r\nRRC is between DHG and FFWP\r\nDMTFW is between NC and NFKN\r\nQJWDPM is between SMQCDG and WFJDCJ\r\nTH is between SHQP and CR\r\nQTPBSQ is -322,-226 from NFM\r\nMFGH is between BJSG and VQNT\r\nMHV is between PCPKVT and M\r\nFPB is +77,-187 from FHN\r\nMGH is at 16739,15713\r\nNQDRFN is +257,+90 from BRMVMF\r\nNMB is between MGHJQ and GJS\r\nHTH is -66,+41 from G\r\nGWRRP is between FQJWF and WV\r\nBFDFF is -21,-103 from HNVW\r\nGTK is -78,+44 from NHWWGN\r\nNTCJKS is -56,+9 from JVD\r\nCWVGM is between RFNHM and VFJGTH\r\nKPCGH is between JKPRG and GQR\r\nQSRW is between MTPVF and NDWWDN\r\nHDTHG is at 15920,14719\r\nSDNQS is -90,+57 from HBNQ\r\nTGB is between FGJW and QPMGF\r\nHFPH is between KFJ and JCMG\r\nWTRMQ is between HQT and WT\r\nTCRB is +13,-183 from SNB\r\nKSBF is between KH and MQ\r\nHMT is between JGB and SHQM\r\nJVHRMB is -255,-164 from SRQ\r\nCQHSVQ is between JQRN and RQ\r\nGCDW is between RDFDDK and WPB\r\nGTDSK is -106,+184 from DFFGHN\r\nSGJFK is between QJG and SKDSQV\r\nSKPS is +87,-60 from GMS\r\nNSPGF is between MFHRFQ and FGTN\r\nVK is at 16275,14186\r\nMNSJHG is -1,+68 from DTBM\r\nQSBS is between PPSG and VQC\r\nHTM is at 16232,15200\r\nTHS is +202,+301 from JNW\r\nJJCR is at 16372,15531\r\nGMTGV is -318,-308 from MWN\r\nMSW is +30,+78 from GS\r\nBNJT is between MNHW and SSSJGH\r\nNC is +87,-186 from QPHGRD\r\nVRFHR is +87,-186 from QPHGRD\r\nSHQP is +198,+113 from GJJ\r\nJCQ is +259,-148 from BBDQV\r\nFR is between DSVM and NBVQ\r\nGBRP is between GQFVMH and FNVN\r\nWV is between HRHPN and VN\r\nCWRTMV is -32,-4 from QGTCJ\r\nGPTH is +177,-179 from JVP\r\nWNF is +32,+4 from DQJ\r\nFSC is at 16307,15884\r\nDPNG is between MJNDBM and TTJSMN\r\nWD is between QVWTF and PVRWMV\r\nQWTTS is +62,+34 from WMVN\r\nRQSK is between DNJQJ and FB\r\nJBNJNH is -106,+184 from DFFGHN\r\nBCCDBK is +19,+151 from CKBNBQ\r\nP is between PFCTW and TVCCDV\r\nMN is between MFGH and TCTW\r\nNPQKK is between NGDG and WRP\r\nWRJCS is +198,+113 from GJJ\r\nRJHKF is -20,+144 from KGRQPG\r\nVGSM is -217,+73 from HHC\r\nMDD is -257,+88 from FGWQTG\r\nBSQ is between SBGQFM and STSM\r\nSDVH is +172,-178 from WPB\r\nNBJ is between SQ and CWN\r\nDHG is +50,-213 from SHRGTM\r\nKVW is between HQT and WT\r\nFKQ is between WBN and RDTF\r\nFVJ is -333,-87 from FDF\r\nTVJJ is +86,-155 from MBRP\r\nGHPQNT is -122,-9 from WMSQFF\r\nSRGDS is +261,+283 from FKKP\r\nWHW is at 16002,15143\r\nQKP is between DKQCD and FRDDM\r\nDPSMTV is +252,-137 from MWMG\r\nSHOVEL is +89,-255 from NRD\r\nGVR is between QWQV and NNPH\r\nWGSGDH is +198,-267 from QHCN\r\nBPW is at 16246,14957\r\nSF is -192,+48 from RKFT\r\nJNV is at 15367,14939\r\nQSNN is at 16240,15439\r\nDWPTMG is at 17293,14869\r\nNGW is -188,+70 from MCKSD\r\nNFP is -81,+181 from JQRNMS\r\nPWCD is between BCQJ and SMKDJ\r\nQCHRMB is at 15949,15763\r\nJJPD is between FKW and BPMD\r\nFHMPC is +4,-173 from MF\r\nNVFJ is at 15294,14369\r\nHTP is between HVQRGN and WWWJ\r\nPFCTW is between HKS and NJ\r\nWD is +141,+7 from HKW\r\nCBSBV is +13,+8 from SV\r\nPRQBD is between FJGCGG and BRGJDR\r\nTVKWW is between MK and SR\r\nKWD is -135,-198 from MGFTT\r\nFDVM is -113,-56 from SMNHM\r\nC is +34,+232 from HST\r\nMNP is +142,+130 from KVPVWN\r\nTGM is -171,-59 from GFMCJ\r\nTWRPR is at 16075,15703\r\nCVPKWQ is -155,+12 from HNNCGD\r\nDCBRP is +33,-172 from MBGF\r\nQDHTJW is -129,-37 from FN\r\nCKPJQ is between VNCQ and HMQSVW\r\nTB is at 15495,13837\r\nWB is between HQCWS and TMK\r\nVQC is between NSNRGH and NQHVPR\r\nBSHGWW is between TG and MT\r\nCRSCRD is between JVRPQT and QFMT\r\nKDVKK is +115,+64 from WJF\r\nRJHKF is -20,+144 from HHBMNF\r\nMFM is between SBSGP and BPMD\r\nBVSRRR is at 16013,15859\r\nKJSMWQ is between FJGCGG and BRGJDR\r\nBVWSWM is +35,+38 from JJMFNQ\r\nBW is at 16214,15554\r\nGK is -150,-45 from BFC\r\nPNVMJB is at 15482,16014\r\nTG is at 17541,15594\r\nTFKF is -217,+73 from HHC\r\nFJB is -3,-43 from WHHKVN\r\nHTP is between PDBG and HVQRGN\r\nJF is -43,+255 from KMQS\r\nVBFS is between DSMRBN and MPFP\r\nPFTSKT is between FMMDWH and KR\r\nDSVM is between MQNJ and DWH\r\nMSW is +30,+78 from SRCT\r\nNS is at 16546,15543\r\nFJB is -3,-43 from HWQ\r\nPRN is -135,-198 from MGFTT\r\nMVDBBD is -81,-50 from CNCM\r\nRFSFHQ is between WKP and MPB\r\nBD is -94,+107 from CN\r\nTSR is between QFCTP and BJFJ\r\nVPRDN is between JPCD and CWM\r\nNW is -138,+28 from JPCNTK\r\nMRMTNC is +203,-138 from RQSK\r\nVBWRHD is between NVFJ and HDTHG\r\nJVDCR is +89,-310 from SGJFK\r\nJQS is between PJQ and RJ\r\nMP is +233,-250 from BFG\r\nHTNFT is -187,+92 from CQNRDR\r\nFKQ is between WBN and TDGRB\r\nQ is between GWRRP and J\r\nPC is +13,+176 from NCBQHK\r\nFHVB is between MKSKNC and KHBJ\r\nHKW is between HWGFGB and DGDG\r\nBHFWGP is at 15736,15787\r\nJKVJVK is -66,-164 from VRVVPT\r\nPRN is between MBQB and SB\r\nNSNRGH is between JJCR and BGW\r\nMPK is between MP and TVGK\r\nNHWWC is between RDHCW and HR\r\nBHR is -29,+26 from GV\r\nBKFVR is between KJDTKW and NGW\r\nFKVH is between NQSPD and NQMMND\r\nSPDSDN is between DMPRN and GFMCJ\r\nJMS is at 17031,15099\r\nMKSKNC is at 16077,16003\r\nHG is +129,+70 from NMVKPM\r\nPFTGJM is +151,-195 from QGTK\r\nMWCDD is -65,-17 from GS\r\nBP is +17,-27 from MTR\r\nWBVK is between T and JCHCKV\r\nRPDKCK is -117,+133 from DFDFRS\r\nSN is +130,+182 from DCVM\r\nFSC is between VBFS and JSTN\r\nBKFNGM is +3,+101 from WGJCRM\r\nTFKF is +203,-193 from VBFKB\r\nDKCM is between VCS and TM\r\nGSDJD is at 17113,14968\r\nRGFCQC is between NFGD and SS\r\nHMQSVW is +12,-178 from WQQSD\r\nBHCNW is -139,-143 from TVKKW\r\nWVWSPJ is -45,+74 from JKVJVK\r\nMSF is between KMQS and DF\r\nHJHM is +320,-227 from HR\r\nRFNHM is -27,+26 from FKVH\r\nFNFGWV is between HGTK and NSPGF\r\nVBD is -138,+98 from QFHRCJ\r\nFJMD is +284,-13 from MF\r\nWBC is at 17496,15153\r\nMRMTNC is between GSTF and GMFGK\r\nKGRQPG is at 16176,15027\r\nSBSGP is between SJSCV and BM\r\nMPFP is +282,-144 from NRGBCG\r\nNNQ is +212,-187 from HPPNB\r\nCRPJC is +52,-119 from BFR\r\nBMD is +95,-87 from VPDP\r\nFQJWF is +262,+333 from DQHV\r\nPRQBD is between JF and MRFHKC\r\nDWH is between RNTVCW and HHVCSR\r\nFF is -77,+187 from SMB\r\nNQMMND is at 16542,14674\r\nJVDD is +133,+317 from RRC\r\nCBG is -187,+164 from NFGD\r\nQPJ is +52,+200 from MBDD\r\nHWKJ is between QFCTP and BJFJ\r\nFPGPR is -100,-153 from HBNQ\r\nKTST is at 16529,15121\r\nMW is between NDV and MRFWV\r\nPTBDJW is -73,-382 from BJB\r\nFGV is at 15227,14644\r\nCCN is +4,-17 from SB\r\nKMC is between HFPH and CBS\r\nJCHCKV is between HTH and R\r\nVBFS is between PK and SKPS\r\nBNTS is at 16368,15007\r\nFG is +160,+75 from DKTDCM\r\nPSNR is -79,+146 from NFF\r\nFCB is +264,-69 from HQNQC\r\n";
            //string puzzleInput = "A is at 10606,13707\r\nB is +17,-161 from A\r\nC is -91,+60 from D\r\nE is at 10379,13888\r\nG is +0,-0 from H\r\nSHOVEL is between F and C\r\nF is at 9960,13817\r\nD is between E and B\n\r";

            List<string> rawInstructions = SepperatePuzzleInput(puzzleInput);
            _instructions = FormatInstructions(rawInstructions);

            List<string> relevantKeys = GetRelevantKeys(_instructions);
            relevantKeys.Reverse();

            Dictionary<string, (int X, int Y)> coordinates = GetCoordinates(relevantKeys);

            Console.WriteLine($"the shovel is buried at: ({coordinates["SHOVEL"].X},{coordinates["SHOVEL"].Y})");
        }
        private static Dictionary<string, (int X, int Y)> GetCoordinates(List<string> relevantKeys)
        {
            Dictionary<string, (int X, int Y)> coordinates = new Dictionary<string, (int X, int Y)>();
            for (int i = 0; i < relevantKeys.Count; i++)
            {
                coordinates[relevantKeys[i]] = FollowInstruction(relevantKeys[i], coordinates);
            }
            coordinates["SHOVEL"] = FollowInstruction("SHOVEL", coordinates);

            return coordinates;
        }
        private static (int X, int Y) FollowInstruction(string key, Dictionary<string, (int X, int Y)> coordinates)
        {
            List<string> instruction = null;
            for (int i = 0; i < _instructions.Count; i++)
            {
                if (_instructions[i][0] == key)
                {
                    instruction = _instructions[i];
                    break;
                }
            }
            switch (instruction.Count)
            {
                case 4:
                    int splitpoint = instruction[3].IndexOf(',');
                    return (int.Parse(instruction[3].Substring(0, splitpoint)), int.Parse(instruction[3].Substring(splitpoint + 1)));
                case 5:
                    string referenceKey = instruction[4];
                    (int X, int Y) vector = GetVector(instruction[2]);
                    return (coordinates[referenceKey].X + vector.X, coordinates[referenceKey].Y + vector.Y);
                case 6:
                    string referenceKey0 = instruction[3];
                    string referenceKey1 = instruction[5];
                    int x = (coordinates[referenceKey1].X + coordinates[referenceKey0].X) / 2;
                    int y = (coordinates[referenceKey1].Y + coordinates[referenceKey0].Y) / 2;
                    return (x, y);
                default:
                    return (-1, -1);
            }
        }
        private static (int X, int Y) GetVector(string instruction)
        {
            int splitpoint = instruction.IndexOf(',');
            string xString = instruction.Substring(0, splitpoint);
            string yString = instruction.Substring(splitpoint + 1);
            int x = 1;
            int y = 1;
            if (xString.IndexOf('-') != -1)
            {
                x = -x;
                xString = xString.Replace("-", "");
            }
            if (yString.IndexOf('-') != -1)
            {
                y = -y;
                yString = yString.Replace("-", "");
            }
            x = x * int.Parse(xString);
            y = y * int.Parse(yString);
            return (x, y);
        }
        private static List<string> GetRelevantKeys(List<List<string>> instructions, List<string> relevantKeys = null, List<string> addedKeys = null)
        {
            if (relevantKeys == null)
            {
                addedKeys = new List<string>();
                relevantKeys = new List<string>();
                List<string> firstKeys = GetOtherKeys("SHOVEL");
                for (int i = 0; i < firstKeys.Count; i++)
                {
                    relevantKeys.Add(firstKeys[i]);
                    addedKeys.Add(firstKeys[i]);
                }
                relevantKeys = GetRelevantKeys(instructions, relevantKeys, addedKeys);
                return relevantKeys;
            }
            if (addedKeys.Count > 0)
            {
                List<string> newKeys = new List<string>();
                foreach (string key in addedKeys)
                {
                    newKeys.Add(key);
                }
                addedKeys.Clear();
                List<List<string>> newRelevantKeys = new List<List<string>>();
                for (int i = 0; i < newKeys.Count; i++)
                {
                    newRelevantKeys.Add(GetOtherKeys(newKeys[i]));
                }
                for (int j = 0; j < newRelevantKeys.Count; j++)
                {
                    for (int i = 0; i < newRelevantKeys[j].Count; i++)
                    {
                        if (!relevantKeys.Contains(newRelevantKeys[j][i]))
                        {
                            relevantKeys.Add(newRelevantKeys[j][i]);
                            addedKeys.Add(newRelevantKeys[j][i]);
                        }
                    }
                }
                relevantKeys = GetRelevantKeys(instructions, relevantKeys, addedKeys);
                return relevantKeys;
            }
            return relevantKeys;
        }
        private static List<string> GetOtherKeys(string key)
        {
            for (int i = 0; i < _instructions.Count; i++)
            {
                if (_instructions[i][0] == key)
                {
                    switch (_instructions[i].Count)
                    {
                        case 4:
                            return [];
                        case 5:
                            return [_instructions[i][4]];
                        case 6:
                            return [_instructions[i][3], _instructions[i][5]];
                        default:
                            return null;
                    }
                }
            }
            return null;
        }
        private static List<List<string>> FormatInstructions(List<string> rawInstructions)
        {
            List<List<string>> instructions = new List<List<string>>();
            foreach (string rawInstruction in rawInstructions)
            {
                List<string> formatted = new List<string>();
                List<int> spaces = GetIndexOfSpaces(rawInstruction);

                List<string> instruction = new List<string>();
                string key = rawInstruction.Substring(0, spaces[0]).Trim();
                instruction.Add(key);
                for (int i = 0; i < spaces.Count - 1; i++)
                {
                    instruction.Add(rawInstruction.Substring(spaces[i], spaces[i + 1] - spaces[i]).Trim());
                }
                instruction.Add(rawInstruction.Substring(spaces[spaces.Count - 1]).Trim());
                instructions.Add(instruction);
            }

            return instructions;
        }
        private static List<int> GetIndexOfSpaces(string instruction, List<int> spaces = null)
        {
            if (spaces == null)
            {
                spaces = new List<int>();
                spaces.Add(instruction.IndexOf(" "));
                spaces = GetIndexOfSpaces(instruction, spaces);
                return spaces;
            }
            int index = instruction.IndexOf(" ", spaces[spaces.Count - 1] + 1);
            if (index != -1)
            {
                spaces.Add(index);
                spaces = GetIndexOfSpaces(instruction, spaces);
                return spaces;
            }
            return spaces;
        }
        private static List<string> SepperatePuzzleInput(string puzzleInput)
        {
            StringBuilder cutter = new StringBuilder();
            List<string> connectionStrings = new List<string>();
            for (int i = 0; i < puzzleInput.Length; i++)
            {
                if (puzzleInput[i] != '\r')
                {
                    cutter.Append(puzzleInput[i]);
                }
                else
                {
                    connectionStrings.Add(cutter.ToString());
                    cutter.Clear();
                    i++;
                }
            }
            return connectionStrings;
        }
    }
}
