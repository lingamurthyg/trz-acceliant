<xsl:stylesheet version="1.0"
xmlns:xsl="http://www.w3.org/1999/XSL/Transform">
  <xsl:template name="qryblock">

    <xsl:if test="../application/name[.!='EPRO']">
      <xsl:if test="../application/page[.!='P']">
        <xsl:if test="query_status/value[.='NA']">
        </xsl:if>
        <xsl:if test="query_status/value[.='P']">
          <a href="#">
            <xsl:attribute name="onclick">
              ShowQueryList('<xsl:value-of select="../crfobjectid"/>','<xsl:value-of select="../visit_id"/>','<xsl:value-of select="../section_id"/>','0','<xsl:value-of select="field_id"/>');
            </xsl:attribute>
            <IMG SRC="../Images/qrypend.png" BORDER="0" ALT="Query Is Raised">
              <xsl:attribute name="NAME">
                <xsl:text>fldqry</xsl:text>
                <xsl:value-of select="field_id"/>
              </xsl:attribute>
            </IMG>
          </a>
        </xsl:if>
        <xsl:if test="query_status/value[.='R']">
          <a href="#">
            <xsl:attribute name="onclick">
              ShowQueryList('<xsl:value-of select="../crfobjectid"/>','<xsl:value-of select="../visit_id"/>','<xsl:value-of select="../section_id"/>','0','<xsl:value-of select="field_id"/>');
            </xsl:attribute>
            <IMG SRC="../Images/qryapp.png" BORDER="0" ALT="Query Is Approved" >
              <xsl:attribute name="NAME">
                <xsl:text>fldqry</xsl:text>
                <xsl:value-of select="field_id"/>
              </xsl:attribute>
            </IMG>
          </a>
        </xsl:if>
        <xsl:if test="query_status/value[.='N']">
          <a href="#">
            <IMG SRC="../Images/noqry.png" BORDER="0" ALT="No Query">
              <xsl:attribute name="NAME">
                <xsl:text>fldqry</xsl:text>
                <xsl:value-of select="field_id"/>
              </xsl:attribute>
            </IMG>
          </a>
        </xsl:if>
        <xsl:if test="query_status/value[.='S']">
          <a href="#">
            <xsl:attribute name="onclick">
              ShowQueryList('<xsl:value-of select="../crfobjectid"/>','<xsl:value-of select="../visit_id"/>','<xsl:value-of select="../section_id"/>','0','<xsl:value-of select="field_id"/>');
            </xsl:attribute>
            <IMG SRC="../Images/qryslvd.png" BORDER="0" ALT="Query Is Resolved">
              <xsl:attribute name="NAME">
                <xsl:text>fldqry</xsl:text>
                <xsl:value-of select="field_id"/>
              </xsl:attribute>
            </IMG>
          </a>
        </xsl:if>
        <xsl:if test="query_status/value[.='U']">
          <a href="#">
            <xsl:attribute name="onclick">
              ShowQueryList('<xsl:value-of select="../crfobjectid"/>','<xsl:value-of select="../visit_id"/>','<xsl:value-of select="../section_id"/>','0','<xsl:value-of select="field_id"/>');
            </xsl:attribute>
            <IMG SRC="../Images/qryapp.png" BORDER="0" ALT="Query Is Answered ">
              <xsl:attribute name="NAME">
                <xsl:text>fldqry</xsl:text>
                <xsl:value-of select="field_id"/>
              </xsl:attribute>
            </IMG>
          </a>
        </xsl:if>
        <xsl:if test="query_status/value[.='A']">
          <a href="#">
            <xsl:attribute name="onclick">
              ShowQueryList('<xsl:value-of select="../crfobjectid"/>','<xsl:value-of select="../visit_id"/>','<xsl:value-of select="../section_id"/>','0','<xsl:value-of select="field_id"/>');
            </xsl:attribute>
            <IMG SRC="../Images/qrypend.png" BORDER="0" ALT="Query Is Pending ">
              <xsl:attribute name="NAME">
                <xsl:text>fldqry</xsl:text>
                <xsl:value-of select="field_id"/>
              </xsl:attribute>
            </IMG>
          </a>
        </xsl:if>
        <xsl:if test="query_status/value[.='B']">
          <a href="#">
            <xsl:attribute name="onclick">
              ShowQueryList('<xsl:value-of select="../crfobjectid"/>','<xsl:value-of select="../visit_id"/>','<xsl:value-of select="../section_id"/>','0','<xsl:value-of select="field_id"/>');
            </xsl:attribute>
            <IMG SRC="../Images/qryqc.png" BORDER="0" ALT="Query Is QC Pending ">
              <xsl:attribute name="NAME">
                <xsl:text>fldqry</xsl:text>
                <xsl:value-of select="field_id"/>
              </xsl:attribute>
            </IMG>
          </a>
        </xsl:if>
        <xsl:if test="query_status/value[.='Q']">
          <a href="#">
            <xsl:attribute name="onclick">
              ShowQueryList('<xsl:value-of select="../crfobjectid"/>','<xsl:value-of select="../visit_id"/>','<xsl:value-of select="../section_id"/>','0','<xsl:value-of select="field_id"/>');
            </xsl:attribute>
            <IMG SRC="../Images/qrypq.png" BORDER="0" ALT="Query In Print Queue ">
              <xsl:attribute name="NAME">
                <xsl:text>fldqry</xsl:text>
                <xsl:value-of select="field_id"/>
              </xsl:attribute>
            </IMG>
          </a>
        </xsl:if>
        <xsl:if test="query_status/value[.='D']">
          <a href="#">
            <xsl:attribute name="onclick">
              ShowQueryList('<xsl:value-of select="../crfobjectid"/>','<xsl:value-of select="../visit_id"/>','<xsl:value-of select="../section_id"/>','0','<xsl:value-of select="field_id"/>');
            </xsl:attribute>
            <IMG SRC="../Images/qrypq.png" BORDER="0" ALT="Query Is Printed ">
              <xsl:attribute name="NAME">
                <xsl:text>fldqry</xsl:text>
                <xsl:value-of select="field_id"/>
              </xsl:attribute>
            </IMG>
          </a>
        </xsl:if>
        <xsl:if test="query_status/value[.='M']">
          <a href="#">
            <xsl:attribute name="onclick">
              ShowQueryList('<xsl:value-of select="../crfobjectid"/>','<xsl:value-of select="../visit_id"/>','<xsl:value-of select="../section_id"/>','0','<xsl:value-of select="field_id"/>');
            </xsl:attribute>
            <IMG SRC="../Images/qryrcvd.png" BORDER="0" ALT="Query Is Received ">
              <xsl:attribute name="NAME">
                <xsl:text>fldqry</xsl:text>
                <xsl:value-of select="field_id"/>
              </xsl:attribute>
            </IMG>
          </a>
        </xsl:if>
        <xsl:if test="query_status/value[.='E']">
          <a href="#">
            <xsl:attribute name="onclick">
              ShowQueryList('<xsl:value-of select="../crfobjectid"/>','<xsl:value-of select="../visit_id"/>','<xsl:value-of select="../section_id"/>','0','<xsl:value-of select="field_id"/>');
            </xsl:attribute>
            <IMG SRC="../Images/qryslvd.png" BORDER="0" ALT="Query In Final QC ">
              <xsl:attribute name="NAME">
                <xsl:text>fldqry</xsl:text>
                <xsl:value-of select="field_id"/>
              </xsl:attribute>
            </IMG>
          </a>
        </xsl:if>
        <xsl:if test="query_status/value[.='F']">
          <a href="#">
            <xsl:attribute name="onclick">
              ShowQueryList('<xsl:value-of select="../crfobjectid"/>','<xsl:value-of select="../visit_id"/>','<xsl:value-of select="../section_id"/>','0','<xsl:value-of select="field_id"/>');
            </xsl:attribute>
            <IMG SRC="../Images/qryclosed.png" BORDER="0" ALT="Query Is Closed ">
              <xsl:attribute name="NAME">
                <xsl:text>fldqry</xsl:text>
                <xsl:value-of select="field_id"/>
              </xsl:attribute>
            </IMG>
          </a>
        </xsl:if>
        <xsl:if test="query_status/value[.='C']">
          <a href="#">
            <xsl:attribute name="onclick">
              ShowQueryList('<xsl:value-of select="../crfobjectid"/>','<xsl:value-of select="../visit_id"/>','<xsl:value-of select="../section_id"/>','0','<xsl:value-of select="field_id"/>');
            </xsl:attribute>
            <IMG SRC="../Images/qryslvd.png" BORDER="0" ALT="Data has been changed ">
              <xsl:attribute name="NAME">
                <xsl:text>fldqry</xsl:text>
                <xsl:value-of select="field_id"/>
              </xsl:attribute>
            </IMG>
          </a>
        </xsl:if>
      </xsl:if>
    </xsl:if>
  </xsl:template>

  <xsl:template name="propertyblock">
    <TR>
      <TD align="left">
        <span style="display:none" >
          <xsl:attribute name="id">
            <xsl:text>spanIcons</xsl:text>
            <xsl:value-of select="field_id" />
          </xsl:attribute>
          <table border="0" align="center" bgcolor="#ffffff" cellpadding="2" cellspacing="0" class="proptable" style="width:94%">
            <TR  class="tbl_header">
              <TD STYLE="WIDTH:80%">
                <span>
                  <xsl:attribute name="id">
                    <xsl:text>spanPropText</xsl:text>
                    <xsl:value-of select="field_id" />
                  </xsl:attribute>
                </span>
              </TD>
              <TD align="right" STYLE="WIDTH:80%">
                <table border="0" align="center" cellpadding="4" cellspacing="0" width="80%">
                  <TR valign="top">
                    <xsl:if test="../showproperty[.='1']">
                      <xsl:if test="./fieldonly[.='N']">
                        <xsl:if test="raise_query/value[.!='NA']">
                          <TD align="center">
                            <span>
                              <a title="Raise a query">
                                <xsl:attribute name="href">
                                  javascript:ShowSREProperty(1,'<xsl:value-of select="../crfobjectid"/>','<xsl:value-of select="../visit_id"/>','<xsl:value-of select="../section_id"/>','<xsl:value-of select="field_id"/>','<xsl:value-of select="field_name"/>')
                                </xsl:attribute>
                                <img src="../images/raisequery.png" border="0" alt="Raise a query" id="raiseqry" style="cursor:hand">
                                </img>
                              </a>
                            </span>
                          </TD>
                        </xsl:if>

                        <TD align="center">
                          <span>
                            <xsl:if test="change_data_withoutqry/value[.!='NA']">
                              <a title="Change data without query">
                                <xsl:attribute name="href">
                                  javascript:ShowSREProperty(2,'<xsl:value-of select="../crfobjectid"/>','<xsl:value-of select="../visit_id"/>','<xsl:value-of select="../section_id"/>','<xsl:value-of select="field_id"/>','<xsl:value-of select="field_name"/>')
                                </xsl:attribute>
                                <img src="../images/changedata.png" border="0" alt="Change data without query" id="changedata" style="cursor:hand">
                                </img>
                              </a>
                            </xsl:if>
                          </span>
                        </TD>
                      </xsl:if>
                    </xsl:if>
                    <TD align="center">
                      <span>
                        <xsl:if test="missing_data/applicable[.!='NA']">
                          <a title="Missing data">
                            <xsl:attribute name="href">
                              javascript:ShowSREProperty(3,'<xsl:value-of select="../crfobjectid"/>','<xsl:value-of select="../visit_id"/>','<xsl:value-of select="../section_id"/>','<xsl:value-of select="field_id"/>','<xsl:value-of select="field_name"/>')
                            </xsl:attribute>
                            <img src="../images/missing.png" border="0" alt="Missing data" id="missdata" style="cursor:hand">
                            </img>
                          </a>
                        </xsl:if>
                      </span>
                    </TD>
                    <xsl:if test="../showproperty[.='1']">
                      <xsl:if test="./fieldonly[.='N']">
                        <TD align="center">
                          <span>
                            <xsl:if test="global_update/value[.!='NA']">
                              <a title="Global Update">
                                <xsl:attribute name="href">
                                  javascript:ShowSREProperty(4,'<xsl:value-of select="../crfobjectid"/>','<xsl:value-of select="../visit_id"/>','<xsl:value-of select="../section_id"/>','<xsl:value-of select="field_id"/>','<xsl:value-of select="field_name"/>')
                                </xsl:attribute>
                                <img src="../images/globalupdate.png" border="0" alt="Global Update" id="globalupdate" style="cursor:hand">

                                </img>
                              </a>
                            </xsl:if>
                          </span>
                        </TD>
                        <xsl:if test="notes/value[.!='NA']">
                          <TD align="center">
                            <span>
                              <a alt="Add Notes">
                                <xsl:attribute name="href">
                                  javascript:ShowSREProperty(5,'<xsl:value-of select="../crfobjectid"/>','<xsl:value-of select="../visit_id"/>','<xsl:value-of select="../section_id"/>','<xsl:value-of select="field_id"/>','<xsl:value-of select="field_name"/>')
                                </xsl:attribute>
                                <img src="../images/note.png" border="0" alt="Add Notes to this item" id="note" style="cursor:hand">

                                </img>
                              </a>
                            </span>
                          </TD>
                        </xsl:if>
                        <xsl:if test="attachments/value[.!='NA']">
                          <TD align="center">
                            <span>
                              <a alt="Attach Files">
                                <xsl:attribute name="href">
                                  javascript:ShowSREProperty(6,'<xsl:value-of select="../crfobjectid"/>','<xsl:value-of select="../visit_id"/>','<xsl:value-of select="../section_id"/>','<xsl:value-of select="field_id"/>','<xsl:value-of select="field_name"/>')
                                </xsl:attribute>
                                <img src="../images/attachment.png" border="0" alt="Attach Files To This Item" id="attach201" style="cursor:hand">

                                </img>
                              </a>
                            </span>
                          </TD>
                        </xsl:if>
                        <xsl:if test="freeze_status/value[.!='NA']">
                          <TD align="center">
                            <span>
                              <a title="Freeze">
                                <xsl:attribute name="href">
                                  javascript:ShowSREProperty(10,'<xsl:value-of select="../crfobjectid"/>','<xsl:value-of select="../visit_id"/>','<xsl:value-of select="../section_id"/>','<xsl:value-of select="field_id"/>','<xsl:value-of select="field_name"/>')
                                </xsl:attribute>
                                <img src="../images/Freeze.png" border="0" alt="Freeze" id="freeze" style="cursor:hand">
                                </img>
                              </a>
                            </span>
                          </TD>
                        </xsl:if>
                        <xsl:if test="lock_status/value[.!='NA']">
                          <TD align="center">
                            <span>
                              <a title="Lock">
                                <xsl:attribute name="href">
                                  javascript:ShowSREProperty(7,'<xsl:value-of select="../crfobjectid"/>','<xsl:value-of select="../visit_id"/>','<xsl:value-of select="../section_id"/>','<xsl:value-of select="field_id"/>','<xsl:value-of select="field_name"/>')
                                </xsl:attribute>
                                <img src="../images/lock.png" border="0" alt="Lock" id="lock" style="cursor:hand">

                                </img>
                              </a>
                            </span>
                          </TD>
                        </xsl:if>
                        <TD align="center">
                        </TD>
                        <xsl:if test="monitor_status/value[.!='NA']">
                          <TD align="center">
                            <span>
                              <a title="Monitor">
                                <xsl:attribute name="href">
                                  javascript:ShowSREProperty(8,'<xsl:value-of select="../crfobjectid"/>','<xsl:value-of select="../visit_id"/>','<xsl:value-of select="../section_id"/>','<xsl:value-of select="field_id"/>','<xsl:value-of select="field_name"/>')
                                </xsl:attribute>
                                <img src="../images/monitor.png" border="0" alt="Monitor" id="monitor" style="cursor:hand">

                                </img>
                              </a>
                            </span>
                          </TD>
                        </xsl:if>
                        <xsl:if test="Audit_status/value[.!='NA']">
                          <TD>
                            <span>
                              <a title="Audit">
                                <xsl:attribute name="href">
                                  javascript:ShowSREProperty(9,'<xsl:value-of select="../crfobjectid"/>','<xsl:value-of select="../visit_id"/>','<xsl:value-of select="../section_id"/>','<xsl:value-of select="field_id"/>','<xsl:value-of select="field_name"/>')
                                </xsl:attribute>
                                <img src="../images/audit.png" border="0" alt="Audit" id="audit" style="cursor:hand">

                                </img>
                              </a>
                            </span>
                          </TD>
                        </xsl:if>
                      </xsl:if>

                    </xsl:if>
                    <xsl:if test="protocol_help/value[.!='NA']">
                      <TD>
                        <span>
                          <a title="Help">
                            <xsl:attribute name="href">
                              javascript:ShowFieldHelp('<xsl:value-of select="field_id"/>',0,'<xsl:value-of select="protocol_help/url"/>')
                            </xsl:attribute>
                            <img src="../images/Help.png" border="0" alt="Help" id="Help" style="cursor:hand">

                            </img>
                          </a>
                        </span>
                      </TD>
                    </xsl:if>
                  </TR>

                </table>
              </TD>
              <TD STYLE="WIDTH:10%"></TD>
            </TR>
            <TR>
              <TD colspan="3" style="height:130px" valign="Top">
                <span>
                  <xsl:attribute name="id">
                    <xsl:text>spanProp</xsl:text>
                    <xsl:value-of select="field_id" />
                  </xsl:attribute>
                  <table style="width:100%" cellpadding="0" cellspacing="0" border="0" class="crfTreeBackGroundColor">
                    <tr>
                      <td>
                        <iframe width="100%" height="175px" frameBorder="0" scrolling="auto">
                          <xsl:attribute name="id">
                            <xsl:text>IFRM</xsl:text>
                            <xsl:value-of select="field_id" />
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
  </xsl:template>

  <xsl:template name="iconblock">
    <xsl:if test="../application/name[.!='EPRO']">
      <td style="width:5%">
        <table border="0">
          <tr>
            <xsl:if test="../application/page[.='P']">
              <xsl:if test="../application/fieldInfo[.='1']">
                <TD>
                  <Font FACE="Arial" style="font-size:10pt;" COLOR="#0000FF">
                    <xsl:value-of select="field_name"/>
                  </Font>
                  <xsl:if test="../application/fieldcontroltype[.='1']">
                    &#160;<Font FACE="Arial" style="font-size:10pt;" COLOR="#0000FF">
                      (<xsl:value-of select="ControlType"/>)
                    </Font>
                    &#160;<Font FACE="Arial" style="font-size:10pt;" COLOR="#0000FF">
                      (<xsl:value-of select="max_len"/>)
                    </Font>
                  </xsl:if>
                  <xsl:if test="((../application/fieldcodelist[.='1']) and (codelist[.!='None']))">
                    &#160;<Font FACE="Arial" style="font-size:10pt;" COLOR="#0000FF">
                      <xsl:value-of select="codelist"/>
                    </Font>
                  </xsl:if>
                </TD>
              </xsl:if>
            </xsl:if>
            <xsl:if test="../application/page[.!='P']">
              <TD>
                <xsl:if test="disable_field[.='N']">
                  <a href="javascript:void(0);">
                    <img id="SpanDropDown" src="../images/dropdown.png" alt="select" align="bottom" style="cursor:hand" border="0">
                      <xsl:if test="./isderived[.='Y']">
                        <xsl:attribute name="style">visibility:hidden;</xsl:attribute>
                      </xsl:if>
                      <xsl:if test="missing_data/applicable[.='NA']">
                        <xsl:attribute name="onClick">
                          ShowSREFieldProperties(0,'<xsl:value-of select="../crfobjectid"/>','<xsl:value-of select="../visit_id"/>','<xsl:value-of select="../section_id"/>','<xsl:value-of select="field_id"/>','<xsl:value-of select="field_name"/>');
                        </xsl:attribute>
                      </xsl:if>
                      <xsl:if test="missing_data/applicable[.='A']">
                        <xsl:attribute name="onClick">
                          ShowSREFieldProperties(3,'<xsl:value-of select="../crfobjectid"/>','<xsl:value-of select="../visit_id"/>','<xsl:value-of select="../section_id"/>','<xsl:value-of select="field_id"/>','<xsl:value-of select="field_name"/>');
                        </xsl:attribute>
                      </xsl:if>
                    </img>
                  </a>
                </xsl:if>
              </TD>
            </xsl:if>
            <TD>&#160;</TD>
            <TD>&#160;</TD>
            <TD>
              <IMG SRC="../Images/missing.png" BORDER="0" ALT="Missing data">
                <xsl:attribute name="id">
                  <xsl:text>imgMissingData_</xsl:text>
                  <xsl:value-of select="field_name" />
                  <xsl:value-of select="../section_id" />
                  <xsl:value-of select="../visit_id" />
                </xsl:attribute>
                <xsl:if test="missing_data/value[.='']">
                  <xsl:attribute name="style">visibility:hidden;</xsl:attribute>
                </xsl:if>
              </IMG>

            </TD>
            <xsl:if test="./fieldonly[.='N']">
              <TD>
                <IMG SRC="../Images/note.png" BORDER="0" ALT="Attach Notes To This Item" >
                  <xsl:attribute name="id">
                    <xsl:text>imgNotes</xsl:text>
                    <xsl:value-of select="field_name" />
                    <xsl:value-of select="../section_id" />
                    <xsl:value-of select="../visit_id" />
                  </xsl:attribute>
                  <xsl:if test="notes/value[.!='Y']">
                    <xsl:attribute name="style">visibility:hidden;</xsl:attribute>
                  </xsl:if>
                </IMG>
              </TD>

              <TD>
                <IMG SRC="../Images/attachment.png" BORDER="0" ALT="Attach Files To This Item" >
                  <xsl:attribute name="id">
                    <xsl:text>imgAttach</xsl:text>
                    <xsl:value-of select="field_name" />
                    <xsl:value-of select="../section_id" />
                    <xsl:value-of select="../visit_id" />
                  </xsl:attribute>
                  <xsl:if test="attachments/value[.!='Y']">
                    <xsl:attribute name="style">visibility:hidden;</xsl:attribute>
                  </xsl:if>
                </IMG>
              </TD>
              <TD>
                <IMG SRC="../Images/freeze.png" BORDER="0" ALT="This Item was froze" >
                  <xsl:attribute name="id">
                    <xsl:text>imgFreeze</xsl:text>
                    <xsl:value-of select="field_name" />
                    <xsl:value-of select="../section_id" />
                    <xsl:value-of select="../visit_id" />
                  </xsl:attribute>
                  <xsl:if test="freeze_status/value[.!='Y']">
                    <xsl:attribute name="style">visibility:hidden;</xsl:attribute>
                  </xsl:if>
                </IMG>
              </TD>
              <TD>
                <IMG SRC="../Images/lock.png" BORDER="0" ALT="This Item Is Locked" >
                  <xsl:attribute name="id">
                    <xsl:text>imgLock</xsl:text>
                    <xsl:value-of select="field_name" />
                    <xsl:value-of select="../section_id" />
                    <xsl:value-of select="../visit_id" />
                  </xsl:attribute>
                  <xsl:if test="lock_status/value[.!='Y']">
                    <xsl:attribute name="style">visibility:hidden;</xsl:attribute>
                  </xsl:if>
                </IMG>
              </TD>
              <TD>
                <IMG SRC="../images/monitor.png" BORDER="0" ALT="This item is Monitored" >
                  <xsl:attribute name="id">
                    <xsl:text>imgMonitor</xsl:text>
                    <xsl:value-of select="field_name" />
                    <xsl:value-of select="../section_id" />
                    <xsl:value-of select="../visit_id" />
                  </xsl:attribute>
                  <xsl:if test="monitor_status/value[.!='Y']">
                    <xsl:attribute name="style">visibility:hidden;</xsl:attribute>
                  </xsl:if>
                </IMG>
              </TD>
            </xsl:if>
          </tr>
        </table>
      </td>
    </xsl:if>
  </xsl:template>

  <xsl:template name="ctrlid">
    <xsl:attribute name="NAME">
      <xsl:value-of select="./field_name" />
      <xsl:value-of select="../section_id" />
      <xsl:value-of select="../visit_id" />
    </xsl:attribute>
    <xsl:attribute name="ID">
      <xsl:value-of select="./field_name" />
      <xsl:value-of select="../section_id" />
      <xsl:value-of select="../visit_id" />
    </xsl:attribute>
  </xsl:template>
  <xsl:template name="dtctrlid">
    <xsl:attribute name="NAME">
      <xsl:text>Dt_</xsl:text>
      <xsl:value-of select="./field_name" />
      <xsl:value-of select="../section_id" />
      <xsl:value-of select="../visit_id" />

    </xsl:attribute>
    <xsl:attribute name="ID">
      <xsl:text>Dt_</xsl:text>
      <xsl:value-of select="./field_name" />
      <xsl:value-of select="../section_id" />
      <xsl:value-of select="../visit_id" />
    </xsl:attribute>

  </xsl:template>
  <xsl:template name="Missingctrlid">
    <xsl:attribute name="NAME">
      <xsl:text>MissingData_</xsl:text>
      <xsl:value-of select="field_name"/>
      <xsl:value-of select="../section_id" />
      <xsl:value-of select="../visit_id"/>
    </xsl:attribute>
    <xsl:attribute name="ID">
      <xsl:text>MissingData_</xsl:text>
      <xsl:value-of select="field_name"/>
      <xsl:value-of select="../section_id" />
      <xsl:value-of select="../visit_id"/>
    </xsl:attribute>
  </xsl:template>
  <xsl:template name="MissingRadioctrlid">
    <xsl:attribute name="NAME">
      <xsl:text>Rd_</xsl:text>
      <xsl:text>MissingData_</xsl:text>
      <xsl:value-of select="field_name"/>
      <xsl:value-of select="../section_id" />
      <xsl:value-of select="../visit_id"/>
    </xsl:attribute>
    <xsl:attribute name="ID">
      <xsl:text>Rd_</xsl:text>
      <xsl:text>MissingData_</xsl:text>
      <xsl:value-of select="field_name"/>
      <xsl:value-of select="../section_id" />
      <xsl:value-of select="../visit_id"/>
    </xsl:attribute>
  </xsl:template>
  <xsl:template name="MissingTablectrlid">
    <xsl:attribute name="NAME">
      <xsl:text>MissingTable_</xsl:text>
      <xsl:value-of select="field_name"/>
      <xsl:value-of select="../section_id" />
      <xsl:value-of select="../visit_id"/>
    </xsl:attribute>
    <xsl:attribute name="ID">
      <xsl:text>MissingTable_</xsl:text>
      <xsl:value-of select="field_name"/>
      <xsl:value-of select="../section_id" />
      <xsl:value-of select="../visit_id"/>
    </xsl:attribute>
  </xsl:template>
  <xsl:template name="MissingReasonTablectrlid">
    <xsl:attribute name="NAME">
      <xsl:text>MissingReasonTable_</xsl:text>
      <xsl:value-of select="field_name"/>
      <xsl:value-of select="../section_id" />
      <xsl:value-of select="../visit_id"/>
    </xsl:attribute>
    <xsl:attribute name="ID">
      <xsl:text>MissingReasonTable_</xsl:text>
      <xsl:value-of select="field_name"/>
      <xsl:value-of select="../section_id" />
      <xsl:value-of select="../visit_id"/>
    </xsl:attribute>
  </xsl:template>
  <xsl:template name="MissingReasonctrlid">
    <xsl:attribute name="NAME">
      <xsl:text>MissingReasonTextArea_</xsl:text>
      <xsl:value-of select="field_name"/>
      <xsl:value-of select="../section_id" />
      <xsl:value-of select="../visit_id"/>
    </xsl:attribute>
    <xsl:attribute name="ID">
      <xsl:text>MissingReasonTextArea_</xsl:text>
      <xsl:value-of select="field_name"/>
      <xsl:value-of select="../section_id" />
      <xsl:value-of select="../visit_id"/>
    </xsl:attribute>
    <xsl:attribute name="VALUE">
      <xsl:value-of select="missing_data/reason_value"/>
    </xsl:attribute>
  </xsl:template>
  <xsl:template name="hiddenblock">

    <INPUT TYPE="hidden" >
      <xsl:attribute name="NAME">
        <xsl:text>hdnblnMissing_</xsl:text>
        <xsl:value-of select="field_name"/>
        <xsl:value-of select="../section_id" />
        <xsl:value-of select="../visit_id"/>
      </xsl:attribute>
      <xsl:attribute name="ID">
        <xsl:text>hdnblnMissing_</xsl:text>
        <xsl:value-of select="field_name"/>
        <xsl:value-of select="../section_id" />
        <xsl:value-of select="../visit_id"/>
      </xsl:attribute>
	  <xsl:attribute name="VALUE">
        <xsl:value-of select="field_value"/>
      </xsl:attribute>
    </INPUT>
    <INPUT TYPE="hidden" >
      <xsl:attribute name="NAME">
        <xsl:text>MissingData_</xsl:text>
        <xsl:value-of select="field_name"/>
        <xsl:value-of select="../section_id" />
        <xsl:value-of select="../visit_id"/>
      </xsl:attribute>
      <xsl:attribute name="ID">
        <xsl:text>MissingData_</xsl:text>
        <xsl:value-of select="field_name"/>
        <xsl:value-of select="../section_id" />
        <xsl:value-of select="../visit_id"/>
      </xsl:attribute>
      <xsl:attribute name="VALUE">
        <xsl:value-of select="missing_data/value"/>
      </xsl:attribute>
    </INPUT>
    <INPUT TYPE="hidden" >
      <xsl:attribute name="NAME">
        <xsl:text>MissingReason_</xsl:text>
        <xsl:value-of select="field_name"/>
        <xsl:value-of select="../section_id" />
        <xsl:value-of select="../visit_id"/>
      </xsl:attribute>
      <xsl:attribute name="ID">
        <xsl:text>MissingReason_</xsl:text>
        <xsl:value-of select="field_name"/>
        <xsl:value-of select="../section_id" />
        <xsl:value-of select="../visit_id"/>
      </xsl:attribute>
      <xsl:attribute name="VALUE">
        <xsl:value-of select="missing_data/reason_value"/>
      </xsl:attribute>
    </INPUT>
    <INPUT TYPE="hidden" >
      <xsl:attribute name="NAME">
        <xsl:text>Field_</xsl:text>
        <xsl:value-of select="field_name"/>
        <xsl:value-of select="../section_id" />
        <xsl:value-of select="../visit_id"/>
      </xsl:attribute>
      <xsl:attribute name="ID">
        <xsl:text>Field_</xsl:text>
        <xsl:value-of select="field_name"/>
        <xsl:value-of select="../section_id" />
        <xsl:value-of select="../visit_id"/>
      </xsl:attribute>
      <xsl:attribute name="VALUE">
        <xsl:value-of select="field_value"/>
      </xsl:attribute>
    </INPUT>
    <INPUT TYPE="hidden" >
      <xsl:attribute name="NAME">
        <xsl:text>Message_</xsl:text>
        <xsl:value-of select="field_name"/>
        <xsl:value-of select="../section_id" />
        <xsl:value-of select="../visit_id"/>
      </xsl:attribute>
      <xsl:attribute name="ID">
        <xsl:text>Message_</xsl:text>
        <xsl:value-of select="field_name"/>
        <xsl:value-of select="../section_id" />
        <xsl:value-of select="../visit_id"/>
      </xsl:attribute>
      <xsl:attribute name="VALUE">
        <xsl:value-of select="field_value"/>
      </xsl:attribute>
    </INPUT>
    
    <xsl:if test="./fieldonly[.='Y']">

      <xsl:if test="missing_data/applicable[.!='NA']">
        <TD align="center">
          <span>
            <a title="Missing data">
              <xsl:attribute name="href">
                javascript:ShowSREProperty(3,'<xsl:value-of select="../crfobjectid"/>','<xsl:value-of select="../visit_id"/>','<xsl:value-of select="../section_id"/>','<xsl:value-of select="field_id"/>','<xsl:value-of select="field_name"/>')
              </xsl:attribute>
              <img src="../images/missing.png" border="0" alt="Missing data" id="Img1" style="cursor:hand">
              </img>
            </a>
          </span>
        </TD>
        <td>
          <span>
            <xsl:attribute name="ID">
              <xsl:text>Spn_hdnblnMissing_</xsl:text>
              <xsl:value-of select="field_name"/>
              <xsl:value-of select="../section_id" />
              <xsl:value-of select="../visit_id"/>
            </xsl:attribute>
          <iframe width="100%" height="175px" frameBorder="0" scrolling="auto">
            <xsl:attribute name="id">
              <xsl:text>IFRM</xsl:text>
              <xsl:value-of select="field_id" />
            </xsl:attribute>
            &#160;
          </iframe>
          </span>
        </td>
      </xsl:if>
    </xsl:if>
 
  </xsl:template>
</xsl:stylesheet>