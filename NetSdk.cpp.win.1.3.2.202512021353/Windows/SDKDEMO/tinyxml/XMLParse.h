#pragma once
#include "tinyxml2.h"
#include "base_type_define.h"
#include <string>
#include <vector>
#include <map>
using namespace tinyxml2;
using namespace std;

class CXMLParse
{
public:
	CXMLParse(void);
	CXMLParse(const std::string &strXML);
	CXMLParse(const char *pXML, tuint32 nLen);
	~CXMLParse(void);

	// Load XML String
	bool LoadXML(const std::string &strXML);

	// Load/save xml file
	bool LoadFile(const std::string &strFile);
	bool SaveFile(const std::string &strFile="");

	// Add Node ***********************************************************************************

	// (strName: element name, supports path names, e.g. ***/dvr; strData: element data)
	const tuint_ptr AddValue(const std::string &strName, const std::string &strData="", bool bCData = false);
	const tuint_ptr AddValue(const std::string &strName, const tuint32 dwData);
	const tuint_ptr AddValue_i32(const std::string &strName, const tint32 dwData);
	const tuint_ptr AddValue_ui64(const std::string &strName, const tuint64 dwData);
	//const tuint_ptr AddValue(const std::string &strName, const GUID &GUIDData);

	// (ptrItem: node position; strData: element data)
	const tuint_ptr AddValue(const tuint_ptr ptrItem, const std::string &strName, const std::string &strData="", bool bCData = false);
	const tuint_ptr AddValue(const tuint_ptr ptrItem, const std::string &strName, const tuint32 dwData);
	const tuint_ptr AddValue_i32(const tuint_ptr ptrItem, const std::string &strName, const tint32 dwData);
	const tuint_ptr AddValue_ui64(const tuint_ptr ptrItem, const std::string &strName, const tuint64 dwData);
	//const tuint_ptr AddValue(const tuint_ptr ptrItem, const std::string &strName, const GUID &GUIDData);
	//////////////////////////////////////////////////////////////////////////
	
	// Setting node data ***********************************************************************************
	// (strName: element name, supports path names, e.g. ***/dvr; strData: element data)
	bool SetValue(const std::string &strName, const std::string &strData, bool bCData = false);
	bool SetValue(const std::string &strName, const tuint32 dwData);
	bool SetValue_i32(const std::string &strName, const tint32 dwData);
	bool SetValue_ui64(const std::string &strName, const tuint64 dwData);
	//bool SetValue(const std::string &strName, const GUID &GUIDData);

	// (ptrItem: node position; strName: child node name strData: node data)
	bool SetValue(const tuint_ptr ptrItem, const std::string &strData, bool bCData = false);
	bool SetValue(const tuint_ptr ptrItem, const std::string &strName, const std::string &strData, bool bCData = false);

	bool SetValue(const tuint_ptr ptrItem, const tuint32 dwData);
	bool SetValue(const tuint_ptr ptrItem, const std::string &strName, const tuint32 dwData);

	bool SetValue_i32(const tuint_ptr ptrItem, const tint32 dwData);
	bool SetValue_i32(const tuint_ptr ptrItem, const std::string &strName, const tint32 dwData);

	bool SetValue_ui64(const tuint_ptr ptrItem, const tuint64 dwData);
	bool SetValue_ui64(const tuint_ptr ptrItem, const std::string &strName, const tuint64 dwData);

	//bool SetValue(const tuint_ptr ptrItem, const GUID &GUIDData);
	//bool SetValue(const tuint_ptr ptrItem, const std::string &strName, const GUID &GUIDData);
	//////////////////////////////////////////////////////////////////////////

	// Setting Element Attributes ***************************************************************************************
	// (strName: element name, strAttrName: attribute name; strData: attribute value)
	bool SetAttribute(const std::string &strName, const std::string &strAttrName, const std::string &strData="");
	bool SetAttribute(const std::string &strName, const std::string &strAttrName, const tuint32 dwData);
	bool SetAttribute_i32(const std::string &strName, const std::string &strAttrName, const tint32 dwData);
	bool SetAttribute_ui64(const std::string &strName, const std::string &strAttrName, const tuint64 dwData);
	//bool SetAttribute(const std::string &strName, const std::string &strAttrName, const GUID &GUIDData);

	// (ptrItem: node position, strAttrName: attribute name; strData: attribute value)
	bool SetAttribute(const tuint_ptr ptrItem, const std::string &strAttrName, const std::string &strData="");
	bool SetAttribute(const tuint_ptr ptrItem, const std::string &strAttrName, const tuint32 dwData);
	bool SetAttribute_i32(const tuint_ptr ptrItem, const std::string &strAttrName, const tint32 dwData);
	bool SetAttribute_ui64(const tuint_ptr ptrItem, const std::string &strAttrName, const tuint64 dwData);
	//bool SetAttribute(const tuint_ptr ptrItem, const std::string &strAttrName, const GUID &GUIDData);
	//////////////////////////////////////////////////////////////////////////

	// Get the node value (the return value is used to determine whether the retrieved node exists or not)************************************************************
	bool GetValueStr(const std::string &strName, std::string &strValue);									 
	bool GetValueDWORD(const std::string &strName, tuint32 &dwValue);		
	bool GetValue_i32(const std::string &strName, tint32 &dwValue);		
	bool GetValue_ui64(const std::string &strName, tuint64 &dwValue);		
	//bool GetValueGUID(const std::string &strName, GUID &GUIDValue);										 

	bool GetValueStr(const tuint_ptr ptrItem, std::string &strValue);									 
	bool GetValueStr(const tuint_ptr ptrItem, const std::string &strName, std::string &strValue);	

	bool GetValueDWORD(const tuint_ptr ptrItem, tuint32 &dwValue);	
	bool GetValueDWORD(const tuint_ptr ptrItem, const std::string &strName, tuint32 &dwValue);	

	bool GetValue_i32(const tuint_ptr ptrItem, tint32 &dwValue);		
	bool GetValue_i32(const tuint_ptr ptrItem, const std::string &strName, tint32 &dwValue);	

	bool GetValue_ui64(const tuint_ptr ptrItem, tuint64 &dwValue);	
	bool GetValue_ui64(const tuint_ptr ptrItem, const std::string &strName, tuint64 &dwValue);	

	//bool GetValueGUID(const tuint_ptr ptrItem, GUID &GUIDValue);	
	//bool GetValueGUID(const tuint_ptr ptrItem, const std::string &strName, GUID &GUIDValue);	

	//////////////////////////////////////////////////////////////////////////////////////////////////

	// Getting Property Values ************************************************************************************************
	bool GetAttributeStr(const std::string &strName, const std::string &strAttrName, std::string &strValue);	 
	bool GetAttributeDWORD(const std::string &strName, const std::string &strAttrName, tuint32 &dwValue);	 
	bool GetAttribute_i32(const std::string &strName, const std::string &strAttrName, tint32 &dwValue);	 
	bool GetAttribute_ui64(const std::string &strName, const std::string &strAttrName, tuint64 &dwValue);	 
    bool GetAttributeGUID(const std::string &strName, const std::string &strAttrName, GUID &GUIDValue);

	bool GetAttributeStr(const tuint_ptr ptrItem, const std::string &strAttrName, std::string &strValue);		 
	bool GetAttributeDWORD(const tuint_ptr ptrItem, const std::string &strAttrName, tuint32 &dwValue);		 
	bool GetAttribute_i32(const tuint_ptr ptrItem, const std::string &strAttrName, tint32 &dwValue);		 
	bool GetAttribute_ui64(const tuint_ptr ptrItem, const std::string &strAttrName, tuint64 &dwValue);		 
    bool GetAttributeGUID(const tuint_ptr ptrItem, const std::string &strAttrName, GUID &GUIDValue);

	// Get all attributes <attribute name, attribute value> under the node, return false if failed.
	bool GetAttributes(const std::string &strNodeName, std::map<std::string, std::string> &AttributeMap);
	bool GetAttributes(tuint_ptr ptrItem, std::map<std::string, std::string> &AttributeMap);
	////////////////////////////////////////////////////////////////////////////////////////////////

	// Delete node*****************************************************************************************
	
	// Delete nodes (including this one)
	void DeleteValue(const std::string &strNodeName);
	void DeleteValue(const tuint_ptr ptrItem);

	// Delete all children under the node (keep this node)
	void DeleteChildrenValue(const std::string &strNodeName);
	void DeleteChildrenValue(const tuint_ptr ptrItem);

	// Delete Attributes*****************************************************************************************
	void DeleteAttribute(const std::string &strNodeName, const std::string &strAttrName);
	void DeleteAttribute(const tuint_ptr ptrItem, const std::string &strAttrName);

	// cloned node****************************************************************************************
	bool CloneValue(const std::string &strName, const std::string &strXML);
	bool CloneValue(const tuint_ptr ptrItem, const std::string &strXML);

	// Get node information in xml form (including all child nodes)***********************************************************
	bool GetXMLData(const std::string &strName, std::string &strXML);
	bool GetXMLData(const tuint_ptr ptrItem, std::string &strXML);

	// Get all child node information in xml form**********************************************************************
	bool GetChildrenXMLData(const std::string &strName, std::string &strXML);
	bool GetChildrenXMLData(const tuint_ptr ptrItem, std::string &strXML);

	// Get the number of child nodes
	tint32 GetChildrenLength(const std::string &strName, const std::string &strChildName="");
	tint32 GetChildrenLength(const tuint_ptr ptrItem, const std::string &strChildName="");

	bool GetItemName(const tuint_ptr ptrItem, std::string &strItemName);

	// Get root node************************************************************************************************
	tuint_ptr GetRootItem(void)const;

	// loop operation****************************************************************************************
	tuint_ptr GetFirstItem(const std::string &strName);						// Get first node position by name
	tuint_ptr GetFirstItem(tuint_ptr ptrItem, const std::string &strName);	// Get the node with the name strName under the node ptrItem.
	tuint_ptr GetChildItem(const tuint_ptr ptrItem);						// Get first child node position based on node position
	tuint_ptr GetNextSiblingItem(const tuint_ptr ptrItem);					// Get next sibling node position based on node position
	tuint_ptr GetNextSiblingItemByName(const tuint_ptr ptrItem,const string &strName); 
	//////////////////////////////////////////////////////////////////////////////////////////////////

	// Get xml document content
	const std::string &GetDoc(void);

private:
    CXMLParse(const CXMLParse  &xmlParse){;}
    const CXMLParse &operator=(const CXMLParse  &xmlParse){return *this;}

private:

	// Creating a new element
	XMLElement *NewElement(const std::string &strName, const std::string &strData ="", XMLNode *pParentNode=0, bool bCData = false);

	// Adding Elements
	tuint_ptr AddElement(const std::string &strName, const std::string &strData="", bool bCData = false);
	tuint_ptr AddElement(const tuint_ptr ptrItem, const std::string &strName, const std::string &strData="", bool bCData = false);
	
	// Find Elements
	XMLElement *FindElement(const std::string &strElement, XMLElement *pXMLElement=0);

	bool SetText(XMLNode *pNode, const char* str, bool bCData);

	// Intercepts strings in paths
	void split(const std::string str,const std::string strPattern, std::vector<std::string> &strResultVec);

	// cloned node
	bool CloneNode(XMLNode *pDestNode, XMLNode *pSrcNode);
    GUID GetGuidFromString(const char *pGUIDStr);
private:
	tinyxml2::XMLDocument m_XMLDocument;
	std::string m_strFile;
	std::string m_strDoc;
};

