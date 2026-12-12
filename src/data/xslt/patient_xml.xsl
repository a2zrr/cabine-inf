<?xml version="1.0" encoding="UTF-8"?>

<xsl:stylesheet
    xmlns:xsl="http://www.w3.org/1999/XSL/Transform"
    xmlns:med="http://www.univ-grenoble-alpes.fr/l3miage/medical"
    xmlns:act="http://www.univ-grenoble-alpes.fr/l3miage/actes"
    exclude-result-prefixes="med act"
    version="1.0">

    <xsl:output method="xml" encoding="UTF-8" indent="yes"/>

    <xsl:variable name="actes" select="document('actes.xml', /)/act:ngap"/>

    <xsl:param name="destinedName">Alécole</xsl:param>

    <xsl:template match="/">
        <xsl:apply-templates select="med:cabinet/med:patients/med:patient[med:nom = $destinedName]"/>
    </xsl:template>

    <!-- le patient-->
    <xsl:template match="med:patient">
        <patient>
            <nom><xsl:value-of select="med:nom"/></nom>
            <prénom><xsl:value-of select="med:prénom"/></prénom>
            <sexe><xsl:value-of select="med:sexe"/></sexe>
            <naissance><xsl:value-of select="med:naissance"/></naissance>
            <numéroSS><xsl:value-of select="med:numéro"/></numéroSS>

            <xsl:apply-templates select="med:adresse"/>

            <!-- la visite la plus recente en premier -->
            <xsl:apply-templates select="med:visite">
                <xsl:sort select="@date" order="descending"/>
            </xsl:apply-templates>
        </patient>
    </xsl:template>

    <!--  l'adresse : étage et numero seulement s'ils existent -->
    <xsl:template match="med:adresse">
        <adresse>
            <xsl:if test="med:étage">
                <étage><xsl:value-of select="med:étage"/></étage>
            </xsl:if>
            <xsl:if test="med:numéro">
                <numéro><xsl:value-of select="med:numéro"/></numéro>
            </xsl:if>
            <rue><xsl:value-of select="med:rue"/></rue>
            <codePostal><xsl:value-of select="med:codePostal"/></codePostal>
            <ville><xsl:value-of select="med:ville"/></ville>
        </adresse>
    </xsl:template>

    <!-- une visite -->
    <xsl:template match="med:visite">
        <xsl:variable name="idInfirmier" select="@intervenant"/>
        <xsl:element name="visite">
            <xsl:attribute name="date">
                <xsl:value-of select="@date"/>
            </xsl:attribute>

            <xsl:apply-templates select="/med:cabinet/med:infirmiers/med:infirmier[@id = $idInfirmier]"/>

            <xsl:apply-templates select="med:acte"/>
        </xsl:element>
    </xsl:template>

    <!--l'intervenant-->
    <xsl:template match="med:infirmier">
        <intervenant>
            <nom><xsl:value-of select="med:nom"/></nom>
            <prénom><xsl:value-of select="med:prénom"/></prénom>
        </intervenant>
    </xsl:template>

    <!--un acte-->
    <xsl:template match="med:acte">
        <xsl:variable name="id" select="@id"/>
        <acte><xsl:value-of select="$actes/act:actes/act:acte[@id = $id]"/></acte>
    </xsl:template>

</xsl:stylesheet>