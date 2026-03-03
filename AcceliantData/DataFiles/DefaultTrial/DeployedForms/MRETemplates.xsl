<xsl:stylesheet version="1.0"
xmlns:xsl="http://www.w3.org/1999/XSL/Transform">
  <xsl:template name="tbl">
    <xsl:attribute name="ID">
      <xsl:value-of select="mr_field_name" />
    </xsl:attribute>
    <xsl:attribute name="NAME">
      <xsl:value-of select="mr_field_name" />
      <xsl:text>MR</xsl:text>
    </xsl:attribute>
  </xsl:template>
  <xsl:template name="qrynavblock">
    <xsl:if test="../../application/name[.!='EPRO']">
      <xsl:attribute name="onclick">
        ShowQueryList('<xsl:value-of select="../crfobjectid"/>','<xsl:value-of select="../visitid"/>','<xsl:value-of select="../section_id"/>','<xsl:value-of select="../rowid"/>');
      </xsl:attribute>
    </xsl:if>
  </xsl:template>

  <xsl:template name="qryblock">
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
    </xsl:if>
    <xsl:if test="../../application/name[.!='EPRO']">
      <xsl:if test="querystatus[.='P']">
        <xsl:call-template name="qrynavblock"></xsl:call-template>
        <IMG SRC="../Images/qrypend.png" BORDER="0" ALT="Query Is Raised"  align="absmiddle">
          <xsl:attribute name="onclick">
            ShowQueryList('<xsl:value-of select="../../crfobjectid"/>','<xsl:value-of select="../../visitid"/>','<xsl:value-of select="../../sectionid"/>','<xsl:value-of select="../rowid"/>','<xsl:value-of select="column_id"/>');
          </xsl:attribute>
        </IMG>

      </xsl:if>
      <xsl:if test="querystatus[.='R']">

        <xsl:call-template name="qrynavblock"></xsl:call-template>
        <IMG SRC="../Images/qryapp.png" BORDER="0" ALT="Query Is Approved"  align="absmiddle">
          <xsl:attribute name="onclick">
            ShowQueryList('<xsl:value-of select="../../crfobjectid"/>','<xsl:value-of select="../../visitid"/>','<xsl:value-of select="../../sectionid"/>','<xsl:value-of select="../rowid"/>','<xsl:value-of select="column_id"/>');
          </xsl:attribute>
        </IMG>

      </xsl:if>
      <xsl:if test="querystatus[.='S']">

        <xsl:call-template name="qrynavblock"></xsl:call-template>
        <IMG SRC="../Images/qryslvd.png" BORDER="0" ALT="Query Is Resolved" align="absmiddle">
          <xsl:attribute name="onclick">
            ShowQueryList('<xsl:value-of select="../../crfobjectid"/>','<xsl:value-of select="../../visitid"/>','<xsl:value-of select="../../sectionid"/>','<xsl:value-of select="../rowid"/>','<xsl:value-of select="column_id"/>');
          </xsl:attribute>
        </IMG>

      </xsl:if>
      <xsl:if test="querystatus[.='U']">

        <xsl:call-template name="qrynavblock"></xsl:call-template>
        <IMG SRC="../Images/qryapp.png" BORDER="0" ALT="Query Is Answered " align="absmiddle">
          <xsl:attribute name="onclick">
            ShowQueryList('<xsl:value-of select="../../crfobjectid"/>','<xsl:value-of select="../../visitid"/>','<xsl:value-of select="../../sectionid"/>','<xsl:value-of select="../rowid"/>','<xsl:value-of select="column_id"/>');
          </xsl:attribute>
        </IMG>

      </xsl:if>
      <xsl:if test="querystatus[.='A']">

        <xsl:call-template name="qrynavblock"></xsl:call-template>
        <IMG SRC="../Images/qrypend.png" BORDER="0" ALT="Query Is Pending " align="absmiddle">
          <xsl:attribute name="onclick">
            ShowQueryList('<xsl:value-of select="../../crfobjectid"/>','<xsl:value-of select="../../visitid"/>','<xsl:value-of select="../../sectionid"/>','<xsl:value-of select="../rowid"/>','<xsl:value-of select="column_id"/>');
          </xsl:attribute>
        </IMG>

      </xsl:if>
      <xsl:if test="querystatus[.='B']">

        <xsl:call-template name="qrynavblock"></xsl:call-template>
        <IMG SRC="../Images/qryqc.png" BORDER="0" ALT="Query Is QC Pending " align="absmiddle">
          <xsl:attribute name="onclick">
            ShowQueryList('<xsl:value-of select="../../crfobjectid"/>','<xsl:value-of select="../../visitid"/>','<xsl:value-of select="../../sectionid"/>','<xsl:value-of select="../rowid"/>','<xsl:value-of select="column_id"/>');
          </xsl:attribute>
        </IMG>

      </xsl:if>
      <xsl:if test="querystatus[.='Q']">

        <xsl:call-template name="qrynavblock"></xsl:call-template>
        <IMG SRC="../Images/qrypq.png" BORDER="0" ALT="Query In Print Queue " align="absmiddle">
          <xsl:attribute name="onclick">
            ShowQueryList('<xsl:value-of select="../../crfobjectid"/>','<xsl:value-of select="../../visitid"/>','<xsl:value-of select="../../sectionid"/>','<xsl:value-of select="../rowid"/>','<xsl:value-of select="column_id"/>');
          </xsl:attribute>
        </IMG>

      </xsl:if>
      <xsl:if test="querystatus[.='D']">

        <xsl:call-template name="qrynavblock"></xsl:call-template>
        <IMG SRC="../Images/qrypq.png" BORDER="0" ALT="Query Is Printed " align="absmiddle">
          <xsl:attribute name="onclick">
            ShowQueryList('<xsl:value-of select="../../crfobjectid"/>','<xsl:value-of select="../../visitid"/>','<xsl:value-of select="../../sectionid"/>','<xsl:value-of select="../rowid"/>','<xsl:value-of select="column_id"/>');
          </xsl:attribute>
        </IMG>

      </xsl:if>
      <xsl:if test="querystatus[.='M']">

        <xsl:call-template name="qrynavblock"></xsl:call-template>
        <IMG SRC="../Images/qryrcvd.png" BORDER="0" ALT="Query Is Received " align="absmiddle">
          <xsl:attribute name="onclick">
            ShowQueryList('<xsl:value-of select="../../crfobjectid"/>','<xsl:value-of select="../../visitid"/>','<xsl:value-of select="../../sectionid"/>','<xsl:value-of select="../rowid"/>','<xsl:value-of select="column_id"/>');
          </xsl:attribute>
        </IMG>

      </xsl:if>
      <xsl:if test="querystatus[.='E']">

        <xsl:call-template name="qrynavblock"></xsl:call-template>
        <IMG SRC="../Images/qryslvd.png" BORDER="0" ALT="Query In Final QC " align="absmiddle">
          <xsl:attribute name="onclick">
            ShowQueryList('<xsl:value-of select="../../crfobjectid"/>','<xsl:value-of select="../../visitid"/>','<xsl:value-of select="../../sectionid"/>','<xsl:value-of select="../rowid"/>','<xsl:value-of select="column_id"/>');
          </xsl:attribute>
        </IMG>

      </xsl:if>
      <xsl:if test="querystatus[.='F']">

        <xsl:call-template name="qrynavblock"></xsl:call-template>
        <IMG SRC="../Images/qryclosed.png" BORDER="0" ALT="Query Is Closed " align="absmiddle">
          <xsl:attribute name="onclick">
            ShowQueryList('<xsl:value-of select="../../crfobjectid"/>','<xsl:value-of select="../../visitid"/>','<xsl:value-of select="../../sectionid"/>','<xsl:value-of select="../rowid"/>','<xsl:value-of select="column_id"/>');
          </xsl:attribute>
        </IMG>

      </xsl:if>
      <xsl:if test="querystatus[.='C']">

        <IMG SRC="../Images/qryslvd.png" BORDER="0" ALT="Data has been changed " align="absmiddle">
          <xsl:attribute name="onclick">
            ShowQueryList('<xsl:value-of select="../../crfobjectid"/>','<xsl:value-of select="../../visitid"/>','<xsl:value-of select="../../sectionid"/>','<xsl:value-of select="../rowid"/>','<xsl:value-of select="column_id"/>');
          </xsl:attribute>
        </IMG>

      </xsl:if>
    </xsl:if>
  </xsl:template>

  <xsl:template name="iconblock">
    <xsl:if test="../application/name[.!='EPRO']">
      <xsl:if test="../application/page[.!='P']">
        <table>
          <tr>
            <td>
              <xsl:if test="../showedit[.!='1']">
                <a>
                  <xsl:attribute name="ID">
                    <xsl:text>ADropDown_Row_</xsl:text>
                    <xsl:value-of select="rowid"/>
                  </xsl:attribute>
                  <xsl:attribute name="NAME">
                    <xsl:text>ADropDown_Row_</xsl:text>
                    <xsl:value-of select="rowid"/>
                  </xsl:attribute>
                  <xsl:if test="mr_missingdata[.='1']">
                    <xsl:attribute name="onClick">
                      ShowMRERowProperties(this,'<xsl:value-of select="../mr_field_name" />','<xsl:value-of select="../crfobjectid"/>','<xsl:value-of select="../visitid"/>','<xsl:value-of select="../sectionid"/>','<xsl:value-of select="rowid" />','<xsl:value-of select="disprowid" />',1);
                    </xsl:attribute>
                  </xsl:if>
                  <xsl:if test="mr_missingdata[.='0']">
                    <xsl:attribute name="onClick">
                      ShowMRERowProperties(this,'<xsl:value-of select="../mr_field_name" />','<xsl:value-of select="../crfobjectid"/>','<xsl:value-of select="../visitid"/>','<xsl:value-of select="../sectionid"/>','<xsl:value-of select="rowid" />','<xsl:value-of select="disprowid" />',0);
                    </xsl:attribute>
                  </xsl:if>
                  <img src="../images/dropdown.png" alt="select" width="12" height="12" align="bottom" style="cursor:hand">
                    <xsl:attribute name="ID">
                      <xsl:text>SpanDropDown_Row_</xsl:text>
                      <xsl:value-of select="rowid"/>
                    </xsl:attribute>
                    <xsl:attribute name="NAME">
                      <xsl:text>SpanDropDown_Row_</xsl:text>
                      <xsl:value-of select="rowid"/>
                    </xsl:attribute>
                  </img>
                </a>
              </xsl:if>
            </td>
            <td>
              <xsl:if test="Froze[.='0']">
                <xsl:if test="../showedit[.='1']">
                  <INPUT TYPE="BUTTON" class="ButtonStyle">
                    <xsl:attribute name="ID">
                      <xsl:text>cmdEdit_</xsl:text>
                      <xsl:value-of select="position()" />
                    </xsl:attribute>
                    <xsl:attribute name="NAME">
                      <xsl:text>cmdEdit_</xsl:text>
                      <xsl:value-of select="position()" />
                    </xsl:attribute>
                    <xsl:attribute name="VALUE">
                      <xsl:value-of select="../resource/edit"/>
                    </xsl:attribute>
                    <xsl:attribute name="onclick">
                      EditRow('<xsl:value-of select="position()" />','<xsl:value-of select="../crfobjectid"/>','<xsl:value-of select="../visitid"/>','<xsl:value-of select="../sectionid"/>','<xsl:value-of select="rowid"/>');
                    </xsl:attribute>
                  </INPUT>
                </xsl:if>
              </xsl:if>
            </td>
            <td>
              <xsl:if test="locked[.='0']">
                <xsl:if test="../showedit[.='1']">
                  <INPUT TYPE="BUTTON" class="ButtonStyle">
                    <xsl:attribute name="ID">
                      <xsl:text>cmdEdit_</xsl:text>
                      <xsl:value-of select="position()" />
                    </xsl:attribute>
                    <xsl:attribute name="NAME">
                      <xsl:text>cmdEdit_</xsl:text>
                      <xsl:value-of select="position()" />
                    </xsl:attribute>
                    <xsl:attribute name="VALUE">
                      <xsl:value-of select="../resource/edit"/>
                    </xsl:attribute>
                    <xsl:attribute name="onclick">
                      EditRow('<xsl:value-of select="position()" />','<xsl:value-of select="../crfobjectid"/>','<xsl:value-of select="../visitid"/>','<xsl:value-of select="../sectionid"/>','<xsl:value-of select="rowid"/>');
                    </xsl:attribute>
                  </INPUT>
                </xsl:if>
              </xsl:if>
            </td>
            <td>
              <xsl:if test="querystatus[.='Y']">
                <IMG SRC="../Images/outstandingqry.png" BORDER="0"></IMG>
              </xsl:if>
            </td>
            <td>

              <xsl:if test="mr_missingdata[.='1']">
                <img src="" alt="Missing data" border="0">
                  <xsl:attribute name="src">
                    <xsl:text>../images/missingsel.png</xsl:text>
                  </xsl:attribute>
                  <xsl:attribute name="ID">
                    <xsl:text>imgMRMissingData_Row_</xsl:text>
                    <xsl:value-of select="rowid"/>
                  </xsl:attribute>
                  <xsl:attribute name="NAME">
                    <xsl:text>imgMRMissingData_Row_</xsl:text>
                    <xsl:value-of select="rowid"/>
                  </xsl:attribute>
                  <xsl:if test="missing_data/value[.='']">
                    <xsl:attribute name="style">visibility:hidden</xsl:attribute>
                  </xsl:if>
                </img>
              </xsl:if>

            </td>
            <td>
              <xsl:if test="monitored[.='1']">
                <IMG SRC="../Images/monitor.png" BORDER="0"></IMG>
              </xsl:if>

            </td>
            <td>
              <xsl:if test="froze[.='1']">
                <IMG SRC="../Images/freeze.png" BORDER="0"></IMG>
              </xsl:if>
            </td>
            <td>
              <xsl:if test="locked[.='1']">
                <IMG SRC="../Images/lock.png" BORDER="0"></IMG>
              </xsl:if>
            </td>
            <td>
              <img src="" alt="Notes" border="0">
                <xsl:attribute name="src">
                  <xsl:text>../images/notes.png</xsl:text>
                </xsl:attribute>
                <xsl:attribute name="ID">
                  <xsl:text>imgMRNotes_Row_</xsl:text>
                  <xsl:value-of select="rowid"/>
                </xsl:attribute>
                <xsl:attribute name="NAME">
                  <xsl:text>imgMRNotes_Row_</xsl:text>
                  <xsl:value-of select="rowid"/>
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
                  <xsl:text>imgMRAttach_Row_</xsl:text>
                  <xsl:value-of select="rowid"/>
                </xsl:attribute>
                <xsl:attribute name="NAME">
                  <xsl:text>imgMRAttach_Row_</xsl:text>
                  <xsl:value-of select="rowid"/>
                </xsl:attribute>
                <xsl:if test="attachpresent[.!='1']">
                  <xsl:attribute name="style">visibility:hidden</xsl:attribute>
                </xsl:if>
              </img>
            </td>
          </tr>
        </table>
      </xsl:if>
    </xsl:if>
  </xsl:template>
  <xsl:template name="alternatecolorblock">
    <xsl:if test="position() mod 2 = 0">
      <xsl:attribute name="STYLE">
        <xsl:value-of select="'background-color:#F7F7F7;'"/>
      </xsl:attribute>
    </xsl:if>
  </xsl:template>
  <xsl:template name="propertyblock">
    <TR>
      <TD align="left">
        <xsl:attribute name="colspan">
          <xsl:value-of select="count(../row/column)+3"/>
        </xsl:attribute>
        <span style="display:none">
          <xsl:attribute name="id">
            <xsl:text>spanMREIcons_Row_</xsl:text>
            <xsl:value-of select="rowid" />
          </xsl:attribute>
          <xsl:attribute name="name">
            <xsl:text>spanMREIcons_Row_</xsl:text>
            <xsl:value-of select="rowid" />
          </xsl:attribute>
          <table border="0" bgcolor="#ffffff" cellpadding="0" cellspacing="0" style=" width:600px;height:30px;" class="proptable">
            <TR class="tbl_header">
              <TD STYLE="WIDTH:80%">
                <span>
                  <xsl:attribute name="id">
                    <xsl:text>spanPropText</xsl:text>
                    <xsl:value-of select="field_id" />
                  </xsl:attribute>
                </span>
              </TD>
              <TD width ="15%" align="right" nowarp="true">
                <table border="0" align="center" cellpadding="2" cellspacing="2">
                  <TR valign="top">
                    <TD>
                      <TABLE>
                        <xsl:attribute name="ID">
                          <xsl:text>colprop_</xsl:text>
                          <xsl:value-of select="rowid" />
                        </xsl:attribute>
                        <TR>
                          <TD align="right">
                            <xsl:if test="mr_QueryStatus[.='1']">
                              <xsl:if test="../showproperty[.='1']">
                                <xsl:if test="../showmreassre[.='0']">
                                  <a href="#" title="Raise a query">
                                    <img src="../images/raisequery.png" alt="Raise a query" border="0">
                                      <xsl:attribute name="ID">
                                        <xsl:text>raiseqry_</xsl:text>
                                        <xsl:value-of select="rowid"/>
                                      </xsl:attribute>
                                      <xsl:attribute name="onclick">
                                        javascript:ShowMREProperty(1,'<xsl:value-of select="../crfobjectid"/>','<xsl:value-of select="../visitid"/>','<xsl:value-of select="../sectionid"/>', this, '<xsl:value-of select="../mr_field_name" />','<xsl:value-of select="disprowid" />');
                                      </xsl:attribute>
                                    </img>
                                  </a>
                                </xsl:if>
                              </xsl:if>
                            </xsl:if>
                          </TD>
                          <TD align="right">
                            <xsl:if test="locked[.='0']">
                              <xsl:if test="mr_FldStatus[.='1']">
                                <xsl:if test="../showproperty[.='1']">
                                  <xsl:if test="../showmreassre[.='0']">
                                    <a href="#" title="Change data without query">
                                      <img src="../images/changedata.png" alt="Change data without query" border="0">
                                        <xsl:attribute name="ID">
                                          <xsl:text>changedata_</xsl:text>
                                          <xsl:value-of select="rowid"/>
                                        </xsl:attribute>
                                        <xsl:attribute name="onclick">
                                          javascript:ShowMREProperty(2,'<xsl:value-of select="../crfobjectid"/>','<xsl:value-of select="../visitid"/>','<xsl:value-of select="../sectionid"/>', this, '<xsl:value-of select="../mr_field_name" />','<xsl:value-of select="disprowid" />');
                                        </xsl:attribute>
                                      </img>
                                    </a>
                                  </xsl:if>
                                </xsl:if>
                              </xsl:if>
                            </xsl:if>
                          </TD>
                          <TD align="right">
                            <xsl:if test="locked[.='0']">
                              <xsl:if test="mr_FldGlobalUpdate[.='1']">
                                <xsl:if test="../showproperty[.='1']">
                                  <xsl:if test="../showmreassre[.='0']">
                                    <a href="#" title="Global Update">
                                      <img src="../images/globalupdate.png" alt="Global Update" border="0">
                                        <xsl:attribute name="ID">
                                          <xsl:text>global_</xsl:text>
                                          <xsl:value-of select="rowid"/>
                                        </xsl:attribute>
                                        <xsl:attribute name="onclick">
                                          javascript:ShowMREProperty(4,'<xsl:value-of select="../crfobjectid"/>','<xsl:value-of select="../visitid"/>','<xsl:value-of select="../sectionid"/>', this, '<xsl:value-of select="../mr_field_name" />','<xsl:value-of select="disprowid" />');
                                        </xsl:attribute>
                                      </img>
                                    </a>
                                  </xsl:if>
                                </xsl:if>
                              </xsl:if>
                            </xsl:if>
                          </TD>
                          <TD>
                            <xsl:if test="mr_Audit[.='1']">
                              <xsl:if test="../showproperty[.='1']">
                                <xsl:if test="../showmreassre[.='0']">
                                  <a href="#" title="Audit">
                                    <img src="../images/audit.png" alt="Audit" border="0">
                                      <xsl:attribute name="ID">
                                        <xsl:text>audit_</xsl:text>
                                        <xsl:value-of select="rowid"/>
                                      </xsl:attribute>
                                      <xsl:attribute name="onclick">
                                        javascript:ShowMREProperty(9,'<xsl:value-of select="../crfobjectid"/>','<xsl:value-of select="../visitid"/>','<xsl:value-of select="../sectionid"/>', this,'<xsl:value-of select="../mr_field_name" />','<xsl:value-of select="disprowid" />');
                                      </xsl:attribute>
                                    </img>
                                  </a>
                                </xsl:if>
                              </xsl:if>
                            </xsl:if>
                          </TD>
                        </TR>
                      </TABLE>
                    </TD>
                    <TD>
                      <TABLE>
                        <xsl:attribute name="ID">
                          <xsl:text>rowprop_</xsl:text>
                          <xsl:value-of select="rowid" />
                        </xsl:attribute>
                        <TR>
                          <TD>
                            <xsl:if test="mr_missingdata[.='1']">
                              <a href="#" title="MissingData">
                                <img src="../images/missing.png" alt="MissingData" border="0">
                                  <xsl:attribute name="onclick">
                                    javascript:ShowMREProperty(3,'<xsl:value-of select="../crfobjectid"/>','<xsl:value-of select="../visitid"/>','<xsl:value-of select="../sectionid"/>', this, '<xsl:value-of select="../mr_field_name" />','<xsl:value-of select="disprowid" />');
                                  </xsl:attribute>
                                  <xsl:attribute name="ID">
                                    <xsl:text>imgMRPropMissingData_Row_</xsl:text>
                                    <xsl:value-of select="rowid"/>
                                  </xsl:attribute>
                                  <xsl:attribute name="NAME">
                                    <xsl:text>imgMRPropMissingData_Row_</xsl:text>
                                    <xsl:value-of select="rowid"/>
                                  </xsl:attribute>
                                </img>
                              </a>
                              <xsl:call-template name="hiddenblock"/>
                            </xsl:if>
                          </TD>

                          <TD align="right">
                            <xsl:if test="mr_Notes[.='1']">
                              <xsl:if test="../showproperty[.='1']">
                                <a href="#" title="Add Notes">
                                  <img src="../images/note.png" alt="Add Notes to this item" border="0">
                                    <xsl:attribute name="ID">
                                      <xsl:text>notes_</xsl:text>
                                      <xsl:value-of select="rowid"/>
                                    </xsl:attribute>
                                    <xsl:attribute name="onclick">
                                      javascript:ShowMREProperty(5,'<xsl:value-of select="../crfobjectid"/>','<xsl:value-of select="../visitid"/>','<xsl:value-of select="../sectionid"/>', this, '<xsl:value-of select="../mr_field_name" />','<xsl:value-of select="disprowid" />');
                                    </xsl:attribute>
                                  </img>
                                </a>
                              </xsl:if>
                            </xsl:if>
                          </TD>
                          <TD align="right">
                            <xsl:if test="mr_attachments[.='1']">
                              <xsl:if test="../showproperty[.='1']">
                                <a href="#" title="Attach Files">

                                  <img src="../images/attachment.png" alt="Attach Files To This Item" border="0">
                                    <xsl:attribute name="ID">
                                      <xsl:text>attach_</xsl:text>
                                      <xsl:value-of select="rowid"/>
                                    </xsl:attribute>
                                    <xsl:attribute name="onclick">
                                      javascript:ShowMREProperty(6,'<xsl:value-of select="../crfobjectid"/>','<xsl:value-of select="../visitid"/>','<xsl:value-of select="../sectionid"/>', this, '<xsl:value-of select="../mr_field_name" />','<xsl:value-of select="disprowid" />');
                                    </xsl:attribute>
                                  </img>
                                </a>
                              </xsl:if>
                            </xsl:if>
                          </TD>
                          <TD align="right">
                            <xsl:if test="mr_FldFreeze[.='1']">
                              <xsl:if test="../showproperty[.='1']">
                                <a href="#" title="Freeze Row">
                                  <img src="../images/freeze.png" alt="Freeze" border="0">
                                    <xsl:attribute name="ID">
                                      <xsl:text>Freeze_</xsl:text>
                                      <xsl:value-of select="rowid"/>
                                    </xsl:attribute>
                                    <xsl:attribute name="onclick">
                                      javascript:ShowMREProperty(10,'<xsl:value-of select="../crfobjectid"/>','<xsl:value-of select="../visitid"/>','<xsl:value-of select="../sectionid"/>', this, '<xsl:value-of select="../mr_field_name" />','<xsl:value-of select="disprowid" />');
                                    </xsl:attribute>
                                  </img>
                                </a>
                              </xsl:if>
                            </xsl:if>
                          </TD>
                          <TD align="right">
                            <xsl:if test="mr_FldlockUnlock[.='1']">
                              <xsl:if test="../showproperty[.='1']">
                                <a href="#" title="Lock Row">

                                  <img src="../images/lock.png" alt="Lock" border="0">
                                    <xsl:attribute name="ID">
                                      <xsl:text>lock_</xsl:text>
                                      <xsl:value-of select="rowid"/>
                                    </xsl:attribute>
                                    <xsl:attribute name="onclick">
                                      javascript:ShowMREProperty(7,'<xsl:value-of select="../crfobjectid"/>','<xsl:value-of select="../visitid"/>','<xsl:value-of select="../sectionid"/>', this, '<xsl:value-of select="../mr_field_name" />','<xsl:value-of select="disprowid" />');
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
                              <xsl:if test="../showproperty[.='1']">
                                <a href="#" title="Monitor">
                                  <img src="../images/monitor.png" alt="Monitor" border="0">
                                    <xsl:attribute name="ID">
                                      <xsl:text>monitor_</xsl:text>
                                      <xsl:value-of select="rowid"/>
                                    </xsl:attribute>
                                    <xsl:attribute name="onclick">
                                      javascript:ShowMREProperty(8,'<xsl:value-of select="../crfobjectid"/>','<xsl:value-of select="../visitid"/>','<xsl:value-of select="../sectionid"/>', this, '<xsl:value-of select="../mr_field_name" />','<xsl:value-of select="disprowid" />');
                                    </xsl:attribute>
                                  </img>
                                </a>

                              </xsl:if>
                            </xsl:if>
                          </TD>
                        </TR>
                      </TABLE>
                    </TD>
                  </TR>
                </table>
              </TD>
            </TR>
            <TR>
              <TD colspan="5" style="height:130px" valign="Top">
                <span>
                  <xsl:attribute name="id">
                    <xsl:text>spanProp</xsl:text>
                    <xsl:value-of select="column_id" />
                    <xsl:text>_</xsl:text>
                    <xsl:value-of select="../rowid" />
                  </xsl:attribute>
                  <table style="width:100%" cellpadding="0" cellspacing="0" border="1" class="crfTreeBackGroundColor">
                    <tr>
                      <td>
                        <iframe width="100%" height="175px" frameBorder="0" scrolling="auto">
                          <xsl:attribute name="id">
                            <xsl:text>IFRM</xsl:text>
                            <xsl:text>_</xsl:text>
                            <xsl:value-of select="rowid" />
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
  <xsl:template name="hiddenblock">
    <xsl:call-template name="qryblock"/>&#160;
    <xsl:if test="position()= 1">
      <INPUT TYPE="hidden" >
        <xsl:attribute name="NAME">
          <xsl:text>MRMissingData_Row_</xsl:text>
          <xsl:value-of select="../rowid" />
        </xsl:attribute>
        <xsl:attribute name="ID">
          <xsl:text>MRMissingData_Row_</xsl:text>
          <xsl:value-of select="../rowid" />
        </xsl:attribute>
        <xsl:attribute name="VALUE">
          <xsl:value-of select="../missing_data/value"/>
        </xsl:attribute>
      </INPUT>
      <INPUT TYPE="hidden" >
        <xsl:attribute name="NAME">
          <xsl:text>MRMissingReason_Row_</xsl:text>
          <xsl:value-of select="../rowid" />
        </xsl:attribute>
        <xsl:attribute name="ID">
          <xsl:text>MRMissingReason_Row_</xsl:text>
          <xsl:value-of select="../rowid" />
        </xsl:attribute>
        <xsl:attribute name="VALUE">
          <xsl:value-of select="../missing_data/reason_value"/>
        </xsl:attribute>
      </INPUT>
    </xsl:if>
    <INPUT TYPE="hidden" >
      <xsl:attribute name="NAME">
        <xsl:text>MRhdnblnMissing_</xsl:text>
        <xsl:value-of select="column_id" />
        <xsl:text>_</xsl:text>
        <xsl:value-of select="../../visitid" />
        <xsl:text>_</xsl:text>
        <xsl:value-of select="../../sectionid" />
        <xsl:text>_</xsl:text>
        <xsl:value-of select="../rowid" />
      </xsl:attribute>
      <xsl:attribute name="ID">
        <xsl:text>MRhdnblnMissing_</xsl:text>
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
        <xsl:text>MRMissingData_Col_</xsl:text>
        <xsl:value-of select="column_id" />
        <xsl:text>_</xsl:text>
        <xsl:value-of select="../../visitid" />
        <xsl:text>_</xsl:text>
        <xsl:value-of select="../../sectionid" />
        <xsl:text>_</xsl:text>
        <xsl:value-of select="../rowid" />
      </xsl:attribute>
      <xsl:attribute name="ID">
        <xsl:text>MRMissingData_Col_</xsl:text>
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
        <xsl:text>MRMissingReason_Col_</xsl:text>
        <xsl:value-of select="column_id" />
        <xsl:text>_</xsl:text>
        <xsl:value-of select="../../visitid" />
        <xsl:text>_</xsl:text>
        <xsl:value-of select="../../sectionid" />
        <xsl:text>_</xsl:text>
        <xsl:value-of select="../rowid" />
      </xsl:attribute>
      <xsl:attribute name="ID">
        <xsl:text>MRMissingReason_Col_</xsl:text>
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
  </xsl:template>
  <xsl:template name="ctrlid">
    <xsl:attribute name="id">
      <xsl:text>MR_</xsl:text>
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
      <xsl:text>MR_</xsl:text>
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
  <xsl:template name="dtctrlid">
    <xsl:attribute name="id">
      <xsl:text>Dt_</xsl:text>
      <xsl:text>MR_</xsl:text>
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
      <xsl:text>Dt_</xsl:text>
      <xsl:text>MR_</xsl:text>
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
    <xsl:text>MR_</xsl:text>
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
  <xsl:template name="searchblock">
    <xsl:if test="../../showproperty[.='1']">
      <xsl:if test="../../search[.='1']">
        <table>
          <tr>
            <td>
              <input type="text" class="TextBoxStyle">
                <xsl:attribute name="ID">
                  <xsl:text>Search_</xsl:text>
                  <xsl:value-of select="column_id" />
                </xsl:attribute>
                <xsl:attribute name="NAME">
                  <xsl:text>Search_</xsl:text>
                  <xsl:value-of select="column_id" />
                </xsl:attribute>
              </input>
            </td>
            <td>
            </td>
            <td></td>
          </tr>
        </table>
      </xsl:if>
    </xsl:if>
  </xsl:template>
  <xsl:template name="rowidblock">
    <input type="text" disabled="true" style="border:none;width:30px;background-color:transparent">
      <xsl:attribute name="class">
        <xsl:value-of select="TextBoxStyle" />
      </xsl:attribute>
      <xsl:attribute name="ID">
        <xsl:text>txtRowNo_</xsl:text>
        <xsl:value-of select="rowid" />
      </xsl:attribute>
      <xsl:attribute name="NAME">
        <xsl:text>txtRowNo_</xsl:text>
        <xsl:value-of select="rowid" />
      </xsl:attribute>
      <xsl:attribute name="value">
        <xsl:value-of select="rowid" />
      </xsl:attribute>
    </input>
    <input type="hidden" >
      <xsl:attribute name="ID">
        <xsl:text>hdnRowNo_</xsl:text>
        <xsl:value-of select="rowid" />
      </xsl:attribute>
      <xsl:attribute name="NAME">
        <xsl:text>hdnRowNo_</xsl:text>
        <xsl:value-of select="rowid" />
      </xsl:attribute>
      <xsl:attribute name="value">
        <xsl:value-of select="rowid" />
      </xsl:attribute>
    </input>
    <xsl:if test="../application/name[.!='EPRO']">
      <xsl:if test="../mr_row_label[.='BLANK']">
        <input type="checkbox">
          <xsl:attribute name="ID">
            <xsl:text>chkRowNo_</xsl:text>
            <xsl:value-of select="rowid" />
          </xsl:attribute>
          <xsl:attribute name="NAME">
            <xsl:text>chkRowNo_</xsl:text>
            <xsl:value-of select="rowid" />
          </xsl:attribute>
          <xsl:attribute name="value">
            <xsl:value-of select="rowid" />
          </xsl:attribute>
        </input>
      </xsl:if>
    </xsl:if>
  </xsl:template>

  <xsl:template name="checkblock">
    <xsl:if test="../../showmreassre[.='0']">
      <table>
        <tr>
          <td>
            <input type="checkbox">
              <xsl:attribute name="ID">
                <xsl:text>cbSelect_</xsl:text>
                <xsl:value-of select="column_id" />
              </xsl:attribute>
              <xsl:attribute name="name">
                <xsl:text>cbSelect_</xsl:text>
                <xsl:value-of select="column_id" />
              </xsl:attribute>
            </input>
          </td>
        </tr>
      </table>
    </xsl:if>
    <xsl:if test="../../showmreassre[.='1']">
      <td>
        <a href="#">
          <img src="../images/close.png" border="0" style="width:10px;height:10px">
            <xsl:attribute name="ID">
              <xsl:text>imbColClose_</xsl:text>
              <xsl:value-of select="column_id" />
            </xsl:attribute>
            <xsl:attribute name="name">
              <xsl:text>imbColClose_</xsl:text>
              <xsl:value-of select="column_id" />
            </xsl:attribute>
            <xsl:attribute name="onclick">
              <xsl:text>CloseColumn(this,'</xsl:text>
              <xsl:value-of select="../../mr_field_name" />
              <xsl:text>')</xsl:text>
            </xsl:attribute>
          </img>
        </a>
      </td>
    </xsl:if>
  </xsl:template>
  <xsl:template name="spanhideid">
    <xsl:attribute name="ID">
      <xsl:text>SPNHIDE_</xsl:text>
      <xsl:value-of select="../rowid" />
      <xsl:text>_</xsl:text>
      <xsl:value-of select="column_id" />
    </xsl:attribute>
    <xsl:attribute name="style">
      <xsl:if test="column_hide[.='1']" >
        <xsl:text>display:none</xsl:text>
      </xsl:if>
    </xsl:attribute>
  </xsl:template>

</xsl:stylesheet>
