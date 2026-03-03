<xsl:stylesheet version="1.0"
xmlns:xsl="http://www.w3.org/1999/XSL/Transform">

  <xsl:template name="tableblock">
    <xsl:attribute name="ID">
      <xsl:value-of select="mr_field_name" />
      <xsl:text>SR</xsl:text>
    </xsl:attribute>
    <xsl:attribute name="NAME">
      <xsl:value-of select="mr_field_name" />
      <xsl:text>SR</xsl:text>
    </xsl:attribute>
  </xsl:template>
  <xsl:template name="qrynavblock">
    <xsl:if test="../../application/name[.!='EPRO']">
      <xsl:attribute name="onclick">
        ShowQueryList('<xsl:value-of select="../../crfobjectid"/>','<xsl:value-of select="../../visitid"/>','<xsl:value-of select="../../sectionid"/>','<xsl:value-of select="../rowid"/>','<xsl:value-of select="column_id"/>');
      </xsl:attribute>
    </xsl:if>
  </xsl:template>

  <xsl:template name="qryblock">
    <xsl:if test="../../application/name[.!='EPRO']">
      <xsl:if test="../../mr_QueryStatus[.='1']">
        <xsl:if test="querystatus[.='P']">
          <a href="#">
            <xsl:call-template name="qrynavblock"></xsl:call-template>
            <IMG SRC="../Images/qrypend.png" BORDER="0" ALT="Query Is Raised">
            </IMG>
          </a>
        </xsl:if>
        <xsl:if test="querystatus[.='R']">
          <a href="#">
            <xsl:call-template name="qrynavblock"></xsl:call-template>
            <IMG SRC="../Images/qryapp.png" BORDER="0" ALT="Query Is Approved" >
            </IMG>
          </a>
        </xsl:if>
        <xsl:if test="querystatus[.='N']">
          <a href="#">
            <IMG SRC="../Images/noqry.png" BORDER="0" ALT="No Query">
            </IMG>
          </a>
        </xsl:if>
        <xsl:if test="querystatus[.='S']">
          <a href="#">
            <xsl:call-template name="qrynavblock"></xsl:call-template>
            <IMG SRC="../Images/qryslvd.png" BORDER="0" ALT="Query Is Resolved">
            </IMG>
          </a>
        </xsl:if>
        <xsl:if test="querystatus[.='U']">
          <a href="#">
            <xsl:call-template name="qrynavblock"></xsl:call-template>
            <IMG SRC="../Images/qryapp.png" BORDER="0" ALT="Query Is Answered ">
            </IMG>
          </a>
        </xsl:if>
        <xsl:if test="querystatus[.='A']">
          <a href="#">
            <xsl:call-template name="qrynavblock"></xsl:call-template>
            <IMG SRC="../Images/qrypend.png" BORDER="0" ALT="Query Is Pending ">
            </IMG>
          </a>
        </xsl:if>
        <xsl:if test="querystatus[.='B']">
          <a href="#">
            <xsl:call-template name="qrynavblock"></xsl:call-template>
            <IMG SRC="../Images/qryqc.png" BORDER="0" ALT="Query Is QC Pending ">
            </IMG>
          </a>
        </xsl:if>
        <xsl:if test="querystatus[.='Q']">
          <a href="#">
            <xsl:call-template name="qrynavblock"></xsl:call-template>
            <IMG SRC="../Images/qrypq.png" BORDER="0" ALT="Query In Print Queue ">
            </IMG>
          </a>
        </xsl:if>
        <xsl:if test="querystatus[.='D']">
          <a href="#">
            <xsl:call-template name="qrynavblock"></xsl:call-template>
            <IMG SRC="../Images/qrypq.png" BORDER="0" ALT="Query Is Printed ">
            </IMG>
          </a>
        </xsl:if>
        <xsl:if test="querystatus[.='M']">
          <a href="#">
            <xsl:call-template name="qrynavblock"></xsl:call-template>
            <IMG SRC="../Images/qryrcvd.png" BORDER="0" ALT="Query Is Received ">
            </IMG>
          </a>
        </xsl:if>
        <xsl:if test="querystatus[.='E']">
          <a href="#">
            <xsl:call-template name="qrynavblock"></xsl:call-template>
            <IMG SRC="../Images/qryslvd.png" BORDER="0" ALT="Query In Final QC ">
            </IMG>
          </a>
        </xsl:if>
        <xsl:if test="querystatus[.='F']">
          <a href="#">
            <xsl:call-template name="qrynavblock"></xsl:call-template>
            <IMG SRC="../Images/qryclosed.png" BORDER="0" ALT="Query Is Closed ">
            </IMG>
          </a>
        </xsl:if>
        <xsl:if test="querystatus[.='C']">
          <a href="#">
            <IMG SRC="../Images/qryslvd.png" BORDER="0" ALT="Data has been changed ">
            </IMG>
          </a>
        </xsl:if>
      </xsl:if>
    </xsl:if>
  </xsl:template>

  <xsl:template name="propertyblock">
    <xsl:if test="../../application/name[.!='EPRO']">
      <TR>
        <TD colspan="4">
          <span style="display:none">
            <xsl:attribute name="id">
              <xsl:text>spanMRESREIcons_Col_</xsl:text>
              <xsl:value-of select="column_id" />
              <xsl:text>_Row_</xsl:text>
              <xsl:value-of select="../rowid" />
            </xsl:attribute>
            <table border="0" bgcolor="#ffffff" cellpadding="0" cellspacing="0" style=" width:94%;" class="proptable" align="center">
              <TR class="tbl_header">
                <TD STYLE="WIDTH:80%">
                  <span>
                    <xsl:attribute name="id">
                      <xsl:text>spanPropText</xsl:text>
                      <xsl:value-of select="field_id" />
                    </xsl:attribute>
                  </span>
                </TD>
                <TD width ="20%" align="right" nowarp="true">
                  <table border="0" align="center" cellpadding="2" cellspacing="2">
                    <TR valign="top">
                      <TD align="right">
                        <xsl:if test="mr_QueryStatus[.='1']">
                          <xsl:if test="../../showproperty[.='1']">
                            <a href="#" title="Raise a query">
                              <img src="../images/raisequery.png" alt="Raise a query" border="0">
                                <xsl:attribute name="onclick">
                                  javascript:ShowMRESREProperty(1,'<xsl:value-of select="../../crfobjectid"/>','<xsl:value-of select="../../visitid"/>','<xsl:value-of select="../../sectionid"/>','<xsl:value-of select="../rowid"/>','<xsl:value-of select="column_id"/>','<xsl:value-of select="../disprowid" />');
                                </xsl:attribute>
                              </img>
                            </a>
                          </xsl:if>
                        </xsl:if>
                      </TD>
                      <TD align="right">
                        <xsl:if test="mr_FldStatus[.='1']">
                          <xsl:if test="../../showproperty[.='1']">
                            <a href="#" title="Change data without query">
                              <img src="../images/changedata.png" alt="Change data without query" border="0">
                                <xsl:attribute name="onclick">
                                  javascript:ShowMRESREProperty(2,'<xsl:value-of select="../../crfobjectid"/>','<xsl:value-of select="../../visitid"/>','<xsl:value-of select="../../sectionid"/>', '<xsl:value-of select="../rowid"/>','<xsl:value-of select="column_id"/>','<xsl:value-of select="../disprowid" />');
                                </xsl:attribute>
                              </img>
                            </a>
                          </xsl:if>
                        </xsl:if>
                      </TD>
                      <TD>
                        <xsl:if test="mr_missingdata[.='1']">
                          <a href="#" title="Missing Data">
                            <img src="../images/missing.png" alt="MissingData" border="0">
                              <xsl:attribute name="onclick">
                                javascript:ShowMRESREProperty(3,'<xsl:value-of select="../../crfobjectid"/>','<xsl:value-of select="../../visitid"/>','<xsl:value-of select="../../sectionid"/>', '<xsl:value-of select="../rowid"/>','<xsl:value-of select="column_id"/>','<xsl:value-of select="../disprowid" />');
                              </xsl:attribute>
                              <xsl:attribute name="ID">
                                <xsl:text>MRSRMissingData_Col_</xsl:text>
                                <xsl:value-of select="rowid"/>
                              </xsl:attribute>
                              <xsl:attribute name="NAME">
                                <xsl:text>MRSRMissingData_Col_</xsl:text>
                                <xsl:value-of select="rowid"/>
                              </xsl:attribute>
                            </img>
                          </a>
                          <!--<xsl:call-template name="hiddenblock"/>-->
                        </xsl:if>
                      </TD>
                      <TD align="right">
                        <xsl:if test="mr_FldGlobalUpdate[.='1']">
                          <xsl:if test="../../showproperty[.='1']">
                            <a href="#" title="Global Update">

                              <img src="../images/globalupdate.png" alt="Global Update" border="0">
                                <xsl:attribute name="onclick">
                                  javascript:ShowMRESREProperty(4,'<xsl:value-of select="../../crfobjectid"/>','<xsl:value-of select="../../visitid"/>','<xsl:value-of select="../../sectionid"/>', '<xsl:value-of select="../rowid"/>','<xsl:value-of select="column_id"/>','<xsl:value-of select="../disprowid" />');
                                </xsl:attribute>
                              </img>
                            </a>
                          </xsl:if>
                        </xsl:if>
                      </TD>
                      <TD align="right">
                        <xsl:if test="mr_Notes[.='1']">
                          <xsl:if test="../../showproperty[.='1']">
                            <a href="#" alt="Add Notes">

                              <img src="../images/note.png" alt="Add Notes to this item" border="0">
                                <xsl:attribute name="onclick">
                                  javascript:ShowMRESREProperty(5,'<xsl:value-of select="../../crfobjectid"/>','<xsl:value-of select="../../visitid"/>','<xsl:value-of select="../../sectionid"/>', '<xsl:value-of select="../rowid"/>','<xsl:value-of select="column_id"/>','<xsl:value-of select="../disprowid" />');
                                </xsl:attribute>
                              </img>
                            </a>
                          </xsl:if>
                        </xsl:if>
                      </TD>
                      <TD align="right">
                        <xsl:if test="mr_attachments[.='1']">
                          <xsl:if test="../../showproperty[.='1']">
                            <a href="#" alt="Attach Files">

                              <img src="../images/attachment.png" alt="Attach Files To This Item" border="0">
                                <xsl:attribute name="onclick">
                                  javascript:ShowMRESREProperty(6,'<xsl:value-of select="../../crfobjectid"/>','<xsl:value-of select="../../visitid"/>','<xsl:value-of select="../../sectionid"/>', '<xsl:value-of select="../rowid"/>','<xsl:value-of select="column_id"/>','<xsl:value-of select="../disprowid" />');
                                </xsl:attribute>
                              </img>
                            </a>
                          </xsl:if>
                        </xsl:if>
                      </TD>
                      <TD align="right">
                        <xsl:if test="mr_FldFreeze[.='1']">
                          <xsl:if test="../../showproperty[.='1']">
                            <a href="#" title="Freeze">

                              <img src="../images/freeze.png" alt="Freeze" border="0">
                                <xsl:attribute name="onclick">
                                  javascript:ShowMRESREProperty(10,'<xsl:value-of select="../../crfobjectid"/>','<xsl:value-of select="../../visitid"/>','<xsl:value-of select="../../sectionid"/>', '<xsl:value-of select="../rowid"/>','<xsl:value-of select="column_id"/>','<xsl:value-of select="../disprowid" />');
                                </xsl:attribute>
                              </img>
                            </a>
                          </xsl:if>
                        </xsl:if>
                      </TD>
                      <TD align="right">
                        <xsl:if test="mr_FldlockUnlock[.='1']">
                          <xsl:if test="../../showproperty[.='1']">
                            <a href="#" title="Lock">

                              <img src="../images/lock.png" alt="Lock" border="0">
                                <xsl:attribute name="onclick">
                                  javascript:ShowMRESREProperty(7,'<xsl:value-of select="../../crfobjectid"/>','<xsl:value-of select="../../visitid"/>','<xsl:value-of select="../../sectionid"/>', '<xsl:value-of select="../rowid"/>','<xsl:value-of select="column_id"/>','<xsl:value-of select="../disprowid" />');
                                </xsl:attribute>
                              </img>
                            </a>
                          </xsl:if>
                        </xsl:if>
                      </TD>
                      <TD align="right">
                      </TD>
                      <TD align="center">
                        <xsl:if test="mr_FldMonitor[.='1']">
                          <xsl:if test="../../showproperty[.='1']">
                            <a href="#" title="Monitor">
                              <img src="../images/monitor.png" alt="Monitor" border="0">
                                <xsl:attribute name="onclick">
                                  javascript:ShowMRESREProperty(8,'<xsl:value-of select="../../crfobjectid"/>','<xsl:value-of select="../../visitid"/>','<xsl:value-of select="../../sectionid"/>', '<xsl:value-of select="../rowid"/>','<xsl:value-of select="column_id"/>','<xsl:value-of select="disprowid" />');
                                </xsl:attribute>
                              </img>
                            </a>
                          </xsl:if>
                        </xsl:if>
                      </TD>
                      <TD>
                        <xsl:if test="mr_Audit[.='1']">
                          <xsl:if test="../../showproperty[.='1']">
                            <a href="#" title="Audit">

                              <img src="../images/audit.png" alt="Audit" border="0">
                                <xsl:attribute name="onclick">
                                  javascript:ShowMRESREProperty(9,'<xsl:value-of select="../../crfobjectid"/>','<xsl:value-of select="../../visitid"/>','<xsl:value-of select="../../sectionid"/>', '<xsl:value-of select="../rowid"/>','<xsl:value-of select="column_id"/>','<xsl:value-of select="disprowid" />');
                                </xsl:attribute>
                              </img>
                            </a>
                          </xsl:if>
                        </xsl:if>
                      </TD>
                      <TD>
                        <xsl:if test="mr_ProtocolHelp/value[.!='N']">
                          <a title="Help">
                            <xsl:attribute name="href">
                              javascript:ShowFieldHelp('<xsl:value-of select="column_id"/>','<xsl:value-of select="../rowid"/>','<xsl:value-of select="mr_ProtocolHelp/url"/>')
                            </xsl:attribute>
                            <img src="../images/help.png" border="0" alt="Help" id="Help" style="cursor:hand">

                            </img>
                          </a>
                        </xsl:if>
                      </TD>
                    </TR>
                  </table>
                </TD>
              </TR>
              <TR>
                <TD colspan="3" style="height:130px" valign="Top">
                  <span>
                    <xsl:attribute name="id">
                      <xsl:text>spanProp</xsl:text>
                      <xsl:value-of select="column_id" />
                      <xsl:text>_</xsl:text>
                      <xsl:value-of select="../rowid" />
                    </xsl:attribute>
                    <table style="width:100%" cellpadding="0" cellspacing="0" border="0" class="crfTreeBackGroundColor">
                      <tr>
                        <td>
                          <iframe width="100%" height="175px" frameBorder="0" scrolling="auto">
                            <xsl:attribute name="id">
                              <xsl:text>IFRM</xsl:text>
                              <xsl:value-of select="column_id" />
                              <xsl:text>_</xsl:text>
                              <xsl:value-of select="../rowid" />
                            </xsl:attribute>
                            &#160;
                          </iframe>
                        </td>
                      </tr>
                    </table>
                  </span>
                </TD>
              </TR>
            </table>
          </span>
        </TD>
      </TR>
    </xsl:if>
  </xsl:template>
  <xsl:template name="iconblock">
    <xsl:if test="../../application/name[.!='EPRO']">
      <xsl:if test="((../../application/page[.='P']) or (../../application/page[.='CRFPRINT']))">
        <xsl:if test="../../application/fieldInfo[.='1']">
          <TD>
            <Font FACE="Arial" style="font-size:10pt;" COLOR="#0000FF">
              <xsl:value-of select="column_name"/>
            </Font>
            <xsl:if test="../../application/fieldcontroltype[.='1']">
              &#160;<Font FACE="Arial" style="font-size:10pt;" COLOR="#0000FF">
                (
                <xsl:choose>
                  <xsl:when test="data_type[.='E']">Edit</xsl:when>
                  <xsl:when test="data_type[.='M']">Multiline</xsl:when>
                  <xsl:when test="data_type[.='R']">Radio</xsl:when>
                  <xsl:when test="data_type[.='K']">Checkbox</xsl:when>
                  <xsl:when test="data_type[.='C']">Combo</xsl:when>
                  <xsl:when test="data_type[.='L']">Listbox</xsl:when>
                </xsl:choose>
                )
              </Font>
              &#160;<Font FACE="Arial" style="font-size:10pt;" COLOR="#0000FF">
                (<xsl:value-of select="max_length"/>)
              </Font>
            </xsl:if>
            <xsl:if test="((../../application/fieldcodelist[.='1']) and (column_codelistname[.!='None']))">
              &#160;<Font FACE="Arial" style="font-size:10pt;" COLOR="#0000FF">
                <xsl:value-of select="column_codelistname"/>
              </Font>
            </xsl:if>
          </TD>
        </xsl:if>
      </xsl:if>
      <xsl:if test="../../application/page[.!='P']">
        <!-- -->
        <xsl:if test="fieldonly[.='N']">
          <td style="width:20%">
            <table>
              <tr>
                <td>
                  <a>
                    <xsl:attribute name="ID">
                      <xsl:text>ADropDown_Col_</xsl:text>
                      <xsl:value-of select="column_id"/>
                    </xsl:attribute>
                    <xsl:attribute name="NAME">
                      <xsl:text>ADropDown_Col_</xsl:text>
                      <xsl:value-of select="column_id"/>
                    </xsl:attribute>
                    <xsl:attribute name="onClick">
                      ShowMRESRERowProperties(9,'<xsl:value-of select="../../crfobjectid"/>','<xsl:value-of select="../../visitid"/>','<xsl:value-of select="../../sectionid"/>','<xsl:value-of select="column_id"/>','<xsl:value-of select="column_name"/>','<xsl:value-of select="../rowid" />','<xsl:value-of select="../disprowid" />');
                    </xsl:attribute>
                    <img src="../images/dropdown.png" alt="select" width="12" height="12" align="bottom" style="cursor:hand">
                      <xsl:if test="./isderived[.='Y']">
                        <xsl:attribute name="style">visibility:hidden;</xsl:attribute>
                      </xsl:if>
                      <xsl:attribute name="ID">
                        <xsl:text>SpanDropDown_Col_</xsl:text>
                        <xsl:value-of select="column_id"/>
                        <xsl:text>_Row_</xsl:text>
                        <xsl:value-of select="../rowid" />
                      </xsl:attribute>
                      <xsl:attribute name="NAME">
                        <xsl:text>SpanDropDown_Col_</xsl:text>
                        <xsl:value-of select="column_id"/>
                        <xsl:text>_Row_</xsl:text>
                        <xsl:value-of select="../rowid" />
                      </xsl:attribute>
                    </img>
                  </a>
                </td>
                <td>
                  <xsl:if test="../../mr_missingdata[.='1']">
                    <img src="" alt="Missing data" border="0">
                      <xsl:attribute name="src">
                        <xsl:text>../images/missingsel.png</xsl:text>
                      </xsl:attribute>
                      <xsl:attribute name="ID">
                        <xsl:text>imgMRSRMissingData_Col_</xsl:text>
                        <xsl:value-of select="column_id"/>
                        <xsl:text>_</xsl:text>
                        <xsl:value-of select="../../visitid" />
                        <xsl:text>_</xsl:text>
                        <xsl:value-of select="../../sectionid" />
                        <xsl:text>_</xsl:text>
                        <xsl:value-of select="../rowid" />
                      </xsl:attribute>
                      <xsl:attribute name="NAME">
                        <xsl:text>imgMRSRMissingData_Col_</xsl:text>
                        <xsl:value-of select="column_id"/>
                        <xsl:text>_</xsl:text>
                        <xsl:value-of select="../../visitid" />
                        <xsl:text>_</xsl:text>
                        <xsl:value-of select="../../sectionid" />
                        <xsl:text>_</xsl:text>
                        <xsl:value-of select="../rowid" />
                      </xsl:attribute>
                      <xsl:if test="missing_data/value[.='']">
                        <xsl:attribute name="style">visibility:hidden</xsl:attribute>
                      </xsl:if>
                    </img>
                  </xsl:if>

                </td>
                <td>
                  <xsl:if test="../../mr_FldMonitor[.='1']">
                    <xsl:if test="monitored[.='1']">
                      <IMG SRC="../Images/icon_fldmon.png" BORDER="0"></IMG>
                    </xsl:if>
                  </xsl:if>
                </td>
                <td>
                  <xsl:if test="../../mr_FldStatus[.='1']">
                    <xsl:if test="froze[.='1']">
                      <IMG SRC="../Images/freeze.png" BORDER="0"></IMG>
                    </xsl:if>
                  </xsl:if>
                </td>
                <td>
                  <xsl:if test="../../mr_FldStatus[.='1']">
                    <xsl:if test="locked[.='1']">
                      <IMG SRC="../Images/lock.png" BORDER="0"></IMG>
                    </xsl:if>
                  </xsl:if>
                </td>
                <td>
                  <img src="" alt="Notes" border="0">
                    <xsl:attribute name="src">
                      <xsl:text>../images/notes.png</xsl:text>
                    </xsl:attribute>
                    <xsl:attribute name="ID">
                      <xsl:text>imgMRSRNotes_Col_</xsl:text>
                      <xsl:value-of select="column_id"/>
                    </xsl:attribute>
                    <xsl:attribute name="NAME">
                      <xsl:text>imgMRSRNotes_Col_</xsl:text>
                      <xsl:value-of select="column_id"/>
                    </xsl:attribute>
                    <xsl:if test="notespresent[.!='1']">
                      <xsl:attribute name="style">visibility:hidden</xsl:attribute>
                    </xsl:if>
                  </img>
                </td>
                <td>
                  <img src="" alt="Attchments" border="0">
                    <xsl:attribute name="src">
                      <xsl:text>../images/attach.png</xsl:text>
                    </xsl:attribute>
                    <xsl:attribute name="ID">
                      <xsl:text>imgMRSRAttach_Col_</xsl:text>
                      <xsl:value-of select="column_id"/>
                    </xsl:attribute>
                    <xsl:attribute name="NAME">
                      <xsl:text>imgMRSRAttach_Col_</xsl:text>
                      <xsl:value-of select="column_id"/>
                    </xsl:attribute>
                    <xsl:if test="attachpresent[.!='1']">
                      <xsl:attribute name="style">visibility:hidden</xsl:attribute>
                    </xsl:if>
                  </img>
                </td>
              </tr>
            </table>
          </td>
        </xsl:if>
      </xsl:if>
    </xsl:if>
    <!--			-->
  </xsl:template>

  <xsl:template name="hiddenblock">
    <INPUT TYPE="hidden" >
      <xsl:attribute name="NAME">
        <xsl:text>hdnblnMissing_</xsl:text>
        <xsl:value-of select="column_id" />
        <xsl:text>_</xsl:text>
        <xsl:value-of select="../../visitid" />
        <xsl:text>_</xsl:text>
        <xsl:value-of select="../../sectionid" />
        <xsl:text>_</xsl:text>
        <xsl:value-of select="../rowid" />
      </xsl:attribute>
      <xsl:attribute name="ID">
        <xsl:text>hdnblnMissing_</xsl:text>
        <xsl:value-of select="column_id" />
        <xsl:text>_</xsl:text>
        <xsl:value-of select="../../visitid" />
        <xsl:text>_</xsl:text>
        <xsl:value-of select="../../sectionid" />
        <xsl:text>_</xsl:text>
        <xsl:value-of select="../rowid" />
      </xsl:attribute>
      <xsl:attribute name="VALUE">
        <xsl:value-of select="missing_data/value"/>
      </xsl:attribute>
    </INPUT>

    <INPUT TYPE="hidden" >
      <xsl:attribute name="NAME">
        <xsl:text>MRSRMissingData_Col_</xsl:text>
        <xsl:value-of select="column_id" />
        <xsl:text>_</xsl:text>
        <xsl:value-of select="../../visitid" />
        <xsl:text>_</xsl:text>
        <xsl:value-of select="../../sectionid" />
        <xsl:text>_</xsl:text>
        <xsl:value-of select="../rowid" />
      </xsl:attribute>
      <xsl:attribute name="ID">
        <xsl:text>MRSRMissingData_Col_</xsl:text>
        <xsl:value-of select="column_id" />
        <xsl:text>_</xsl:text>
        <xsl:value-of select="../../visitid" />
        <xsl:text>_</xsl:text>
        <xsl:value-of select="../../sectionid" />
        <xsl:text>_</xsl:text>
        <xsl:value-of select="../rowid" />
      </xsl:attribute>
      <xsl:attribute name="VALUE">
        <xsl:value-of select="missing_data/value"/>
      </xsl:attribute>
    </INPUT>
    <INPUT TYPE="hidden" >
      <xsl:attribute name="NAME">
        <xsl:text>MRSRMissingReason_Col_</xsl:text>
        <xsl:value-of select="column_id" />
        <xsl:text>_</xsl:text>
        <xsl:value-of select="../../visitid" />
        <xsl:text>_</xsl:text>
        <xsl:value-of select="../../sectionid" />
        <xsl:text>_</xsl:text>
        <xsl:value-of select="../rowid" />
      </xsl:attribute>
      <xsl:attribute name="ID">
        <xsl:text>MRSRMissingReason_Col_</xsl:text>
        <xsl:value-of select="column_id" />
        <xsl:text>_</xsl:text>
        <xsl:value-of select="../../visitid" />
        <xsl:text>_</xsl:text>
        <xsl:value-of select="../../sectionid" />
        <xsl:text>_</xsl:text>
        <xsl:value-of select="../rowid" />
      </xsl:attribute>
      <xsl:attribute name="VALUE">
        <xsl:value-of select="missing_data/reason_value"/>
      </xsl:attribute>
    </INPUT>


    <xsl:if test="./fieldonly[.='Y']">
      <td>

        <a href="#" title="Missing Data">
          <img src="../images/missing.png" alt="MissingData" border="0">
            <xsl:attribute name="onclick">
              javascript:ShowMRESREProperty(3, '<xsl:value-of select="../../crfobjectid"/>','<xsl:value-of select="../../visitid"/>','<xsl:value-of select="../../sectionid"/>', '<xsl:value-of select="../rowid"/>','<xsl:value-of select="column_id"/>','<xsl:value-of select="../disprowid" />');
            </xsl:attribute>
            <xsl:attribute name="ID">
              <xsl:text>MRSRMissingData_Col_</xsl:text>
              <xsl:value-of select="rowid"/>
            </xsl:attribute>
            <xsl:attribute name="NAME">
              <xsl:text>MRSRMissingData_Col_</xsl:text>
              <xsl:value-of select="rowid"/>
            </xsl:attribute>
          </img>
        </a>
      </td>
      <td>
        <span>
          <xsl:attribute name="ID">
            <xsl:text>Spn_hdnblnMissing_</xsl:text>
            <xsl:value-of select="column_id" />
            <xsl:text>_</xsl:text>
            <xsl:value-of select="../../visitid" />
            <xsl:text>_</xsl:text>
            <xsl:value-of select="../../sectionid" />
            <xsl:text>_</xsl:text>
            <xsl:value-of select="../rowid" />
          </xsl:attribute>
          <iframe width="100%" height="175px" frameBorder="0" scrolling="auto">
            <xsl:attribute name="id">
              <xsl:text>IFRM</xsl:text>
              <xsl:value-of select="column_id" />
              <xsl:text>_</xsl:text>
              <xsl:value-of select="../rowid" />
            </xsl:attribute>
            &#160;
          </iframe>
        </span>
      </td>
    </xsl:if>
  </xsl:template>
  <xsl:template name="ctrlid">
    <xsl:attribute name="id">
      <xsl:text>MRSR_</xsl:text>
      <xsl:value-of select="column_name" />
      <xsl:text>_</xsl:text>
      <xsl:value-of select="column_id" />
      <xsl:text>_</xsl:text>
      <xsl:value-of select="../../visitid" />
      <xsl:text>_</xsl:text>
      <xsl:value-of select="../../sectionid" />
      <xsl:text>_</xsl:text>
      <xsl:value-of select="../rowid" />
    </xsl:attribute>
    <xsl:attribute name="name">
      <xsl:text>MRSR_</xsl:text>
      <xsl:value-of select="column_name" />
      <xsl:text>_</xsl:text>
      <xsl:value-of select="column_id" />
      <xsl:text>_</xsl:text>
      <xsl:value-of select="../../visitid" />
      <xsl:text>_</xsl:text>
      <xsl:value-of select="../../sectionid" />
      <xsl:text>_</xsl:text>
      <xsl:value-of select="../rowid" />
    </xsl:attribute>
  </xsl:template>
  <xsl:template name="MRFldID">
    <xsl:text>MRSR_</xsl:text>
    <xsl:value-of select="column_name" />
    <xsl:text>_</xsl:text>
    <xsl:value-of select="column_id" />
    <xsl:text>_</xsl:text>
    <xsl:value-of select="../../visitid" />
    <xsl:text>_</xsl:text>
    <xsl:value-of select="../../sectionid" />
    <xsl:text>_</xsl:text>
    <xsl:value-of select="../rowid" />
  </xsl:template>
  <xsl:template name="rowstyleblock">
    <xsl:if test="position() mod 2 = 1">
      <xsl:attribute name="class">
        <xsl:text>crfrowaltstyle</xsl:text>
      </xsl:attribute>
    </xsl:if>
    <xsl:if test="position() mod 2 = 0">
      <xsl:attribute name="class">
        <xsl:text>crfrowstyle</xsl:text>
      </xsl:attribute>
    </xsl:if>
  </xsl:template>
</xsl:stylesheet>