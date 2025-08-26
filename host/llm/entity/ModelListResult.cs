namespace LinkToolAddin.host.llm.entity;

using System.Collections.Generic;

public partial class DataItem
{
    /// <summary>
    /// 
    /// </summary>
    public string id { get; set; }
    /// <summary>
    /// 
    /// </summary>
    public string @object { get; set; }
    /// <summary>
    /// 
    /// </summary>
    public int created { get; set; }
    /// <summary>
    /// 
    /// </summary>
    public string owned_by { get; set; }
}

public class ModelListResult
{
    /// <summary>
    /// 
    /// </summary>
    public string @object { get; set; }
    /// <summary>
    /// 
    /// </summary>
    public List <DataItem > data { get; set; }
}