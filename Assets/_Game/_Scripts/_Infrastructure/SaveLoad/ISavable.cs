using System;

namespace _Game._Scripts._Infrastructure.SaveLoad
{
    public interface ISavable
    {
        Type DataType { get; }
        string SavePath { get; }
        
        object GetData();
        void SetData(object data);
        void SetInitialData();
    }
}