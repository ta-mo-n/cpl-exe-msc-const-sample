namespace cpl_exe_msc_const_sample
{
    internal static class MscConst
    {
        /// <summary>
        /// グループポリシー
        /// </summary>
        public const string GPEDIT_MSC = "gpedit.msc";

        /// <summary>
        /// レジストリ
        /// </summary>
        public const string REGEDIT_MSC = "regedit.exe";
#if false
        public const string REGEDIT_MSC = "regedt32.exe";
#endif
        /// <summary>
        /// ディスクの管理
        /// </summary>
        public const string DISKMGMT_MSC = "diskmgmt.msc";

        /// <summary>
        /// サービス
        /// </summary>
        public const string SERVICES_MSC = "services.msc";

        /// <summary>
        /// ユーザー管理
        /// </summary>
        public const string LUSRMGR_MSC = "lusrmgr.msc";
    }
}
