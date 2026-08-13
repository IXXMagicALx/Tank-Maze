using System;
using System.Collections;
using System.Collections.Generic;
using System.Reflection;
using Unity.VisualScripting;
using UnityEngine;


public class PlayerPrefsDataMgr
{
    //单例模式
    private static PlayerPrefsDataMgr instance = new PlayerPrefsDataMgr();
    public static PlayerPrefsDataMgr Instance => instance;
    //私有构造避免在外部实例化
    private PlayerPrefsDataMgr() { }

    /// <summary>
    /// 存储数据
    /// </summary>
    /// <param name="data">数据对象</param>
    /// <param name="keyName">数据唯一key，用于区分不同对象</param>
    public void SaveData(object data , string keyName)
    {
        //通过Type得到传入数据对象的所有字段
        //然后结合PlayerPrefs进行存储
        #region 1.获取传入对象的所有公共成员变量
        Type dataType = data.GetType();
        //得到所有公共成员变量，然后用公共成员变量数组存起来
        FieldInfo[] infos = dataType.GetFields();
        #endregion
        //自己定义一个键的规则
        //数据类型_keyName_字段类型_字段名
        string saveKeyName = null;
        FieldInfo info;
        #region 2.遍历这些成员变量进行数据存储
        for (int i = 0; i < infos.Length; i++)
        {
            info = infos[i];
            saveKeyName = $"{keyName}_{dataType.Name}_{info.FieldType.Name}_{info.Name}";
            //例如：PlayerInfo_Player1_Int32_age

            //GetValue()来获取值
            SaveValue(info.GetValue(data),saveKeyName);
        }
        #endregion

    }
    private void SaveValue(object value, string saveKeyName)
    {
        //获取成员变量的类型然后根据类型进行存储
        Type valueType = value.GetType();
        #region 常规变量类型
        if (valueType == typeof(int))
        {
            Debug.Log($"存储int {saveKeyName}");
            PlayerPrefs.SetInt(saveKeyName, (int)value);
        }
        else if (valueType == typeof(float))
        {
            Debug.Log($"存储float {saveKeyName}");
            PlayerPrefs.SetFloat(saveKeyName, (float)value);
        }
        else if (valueType == typeof(string))
        {
            Debug.Log($"存储string {saveKeyName}");
            PlayerPrefs.SetString(saveKeyName, value.ToString());
        }
        else if (valueType == typeof(bool))
        {
            Debug.Log($"存储bool {saveKeyName}");
            //自定义规则存储bool类型，true为1，false为0
            PlayerPrefs.SetInt(saveKeyName, (bool)value ? 1 : 0);
        }
        #endregion
        #region 存储List
        //先判断是不是List类型
        //IList接口是List的父类，根据值的类能否为IList分配空间判断
        //值是不是IList的子类来大致确定，他是不是List类
        else if (typeof(IList).IsAssignableFrom(valueType))
        {
            //如果判断为true则证明99%是List类
            //父类装子类(因为value是Object类型无法直接用索引获取信息，转成IList可以通过索引获取信息)
            IList list = value as IList;
            //先存储List的数量
            PlayerPrefs.SetInt(saveKeyName, list.Count);
            //再遍历存储List的数据
            for (int i = 0; i < list.Count; i++)
            {
                //因为无法确定是什么类型的数据
                //所以进行递归再次判断是int、float、string中的哪种
                SaveValue(list[i] , $"{saveKeyName}_{i}");
                //存储时名字后加索引防止重名覆盖
            }

        }
        #endregion
        #region 存储Dictionary
        else if(typeof(IDictionary).IsAssignableFrom(valueType))
        {
            //父类装子类
            IDictionary dic = value as IDictionary;
            //存字典的长度
            PlayerPrefs.SetInt(saveKeyName, dic.Count);
            //遍历存储字典里面的具体值
            //注意：字典不支持下标索引所以，只能通过迭代器遍历
            //但是IDictionary支持下标索引
            int index = 0;
            //遍历所有键
            foreach(object key in dic.Keys)
            {
                SaveValue(key, $"{saveKeyName}_KEY_{index}");
                SaveValue(dic[key], $"{saveKeyName}_VALUE_{index}");
                index++;
            }
            
        }
        #endregion
        #region 存储自定义类成员
        else
        {
            SaveData(value, saveKeyName);
        }
        #endregion

    }
    /// <summary>
    /// 读取数据
    /// </summary>
    /// <param name="type">对象类型</param>
    /// <param name="keyName">数据唯一key，用于区分不同对象</param>
    /// <returns></returns>
    public object LoadData(Type type, string keyName)
    {
        //依据传入的类型和key
        //然后结合PlayerPrefs进行读取返回出对象
        #region 1.根据传入的类型实例化出一个对象,用来存储数据
        object data = Activator.CreateInstance(type);
        #endregion
        #region 2.得到该类的所有公共成员变量
        FieldInfo[] infos = type.GetFields();
        #endregion
        string loadKeyName = null;
        FieldInfo info;
        #region 3.遍历所有成员公共变量进行读取
        for (int i = 0; i < infos.Length; i++)
        {
            info = infos[i];
            loadKeyName = $"{keyName}_{type.Name}_{info.FieldType.Name}_{info.Name}";
            //根据loadKeyName去读取数据
            //填充数据
            info.SetValue(data, LoadValue(info.FieldType,loadKeyName));
            
        }

        #endregion

        return data;
    }

    private object LoadValue(Type fieldType,string loadKeyName)
    {
        //根据字段类型来判断
        #region 读取常规变量类型
        if (fieldType == typeof(int))
        {
            Debug.Log($"读取int {loadKeyName}");
            return PlayerPrefs.GetInt(loadKeyName);
        }
        else if (fieldType == typeof(float))
        {
            Debug.Log($"读取float {loadKeyName}");
            return PlayerPrefs.GetFloat(loadKeyName);
        }
        else if (fieldType == typeof(string))
        {
            Debug.Log($"读取string {loadKeyName}");
            return PlayerPrefs.GetString(loadKeyName);
        }
        else if (fieldType == typeof(bool))
        {
            Debug.Log($"读取bool {loadKeyName}");
            return PlayerPrefs.GetInt(loadKeyName) == 1 ? true : false;
        }
        #endregion
        #region 读取List
        //先判断是不是List类型
        else if (typeof(IList).IsAssignableFrom(fieldType))
        {
            //先得到数量
            int Count = PlayerPrefs.GetInt(loadKeyName);
            //实例化一个List对象来存读取出的数据
            IList list = Activator.CreateInstance(fieldType) as IList;
            //遍历存入数据
            for (int i = 0; i < Count; i++)
            {
                //GetGenericArguments通过反射获取泛型类型
                list.Add(LoadValue(fieldType.GetGenericArguments()[0], $"{loadKeyName}_{i}"));
            }

            return list;
            
        }
        #endregion
        #region 读取Dictionary
        //先判断是不是Dictionary类型
        else if(typeof(IDictionary).IsAssignableFrom(fieldType))
        {
            //先得到数量
            int Count = PlayerPrefs.GetInt(loadKeyName);
            //实例化一个Dictionary对象来存读取出的数据
            IDictionary dic = Activator.CreateInstance(fieldType) as IDictionary;
            //得到泛型的类型
            Type[] KVType = fieldType.GetGenericArguments();
            //循环遍历读取数据
            for(int i = 0; i < Count; i++)
            {
                //读取健和值
                dic.Add(LoadValue(KVType[0], $"{loadKeyName}_KEY_{i}"), 
                        LoadValue(KVType[1], $"{loadKeyName}_VALUE_{i}"));
            }

            return dic;

        }
        #endregion
        #region 读取自定义类
        else
        {
            return LoadData(fieldType, loadKeyName);
        }
        #endregion
        
    }
}
