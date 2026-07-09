using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using GameFramework.Data;
using GameFramework.DataTable;

namespace Flower.Data
{
    public sealed class BonusItem : DataBase
    {
        private IDataTable<DRBonusItem> dtBonusItem;
        private Dictionary<int, DRBonusItem> dicBonusItemData;

        protected override void OnInit()
        {
            dicBonusItemData = new Dictionary<int, DRBonusItem>();
        }

        protected override void OnPreload()
        {
            LoadDataTable("BonusItem");
        }

        protected override void OnLoad()
        {
            dtBonusItem = GameEntry.DataTable.GetDataTable<DRBonusItem>();
            if (dtBonusItem == null)
                throw new System.Exception("Can not get data table BonusItem");

            
            DRBonusItem[] drItems = dtBonusItem.GetAllDataRows();
            foreach (var drItem in drItems)
            {
                dicBonusItemData.Add(drItem.Id, drItem);
            }
        }

        public DRBonusItem GetBonusItemData(int id)
        {
            if (dicBonusItemData.ContainsKey(id))
            {
                return dicBonusItemData[id];
            }

            return null;
        }
        
        protected override void OnUnload()
        {
            GameEntry.DataTable.DestroyDataTable<DRBonusItem>();
            dtBonusItem = null;
            dicBonusItemData = null;
        }

        protected override void OnShutdown()
        {
        }
    }

}