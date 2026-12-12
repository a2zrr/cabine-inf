<?xml version="1.0" encoding="UTF-8"?>

<xsl:stylesheet
    xmlns:xsl="http://www.w3.org/1999/XSL/Transform"
    xmlns:med="http://www.univ-grenoble-alpes.fr/l3miage/medical"
    xmlns:act="http://www.univ-grenoble-alpes.fr/l3miage/actes"
    exclude-result-prefixes="med act"
    version="1.0">

    <xsl:output method="html"/>

    <xsl:variable name="actes" select="document('actes.xml', /)/act:ngap"/>

    <!-- parametre global : identifiant de l'infirmiere -->
    <xsl:param name="destinedId">001</xsl:param>


    <xsl:template match="/">
        <!-- les patients qui ont une visite avec cette infirmiere -->
        <xsl:variable name="mesPatients"
                      select="med:cabinet/med:patients/med:patient[med:visite/@intervenant = $destinedId]"/>
        <xsl:variable name="nb" select="count($mesPatients)"/>

        <html>
            <head>
                <meta http-equiv="Content-Type" content="text/html; charset=UTF-8"/>
                <title>Page de l'infirmière</title>
                <link rel="stylesheet" href="../css/infirmierPage.css"/>
                <!-- le script openFacture-->
                <script type="text/javascript" src="../js/buttonScript.js"><xsl:text> </xsl:text></script>
            </head>
            <body>
                <!-- l accueil -->
                <p>Bonjour <xsl:value-of select="med:cabinet/med:infirmiers/med:infirmier[@id = $destinedId]/med:prénom"/></p>
                <p>Aujourd'hui , vous avez <xsl:value-of select="$nb"/> patients </p>

                <!-- ces patients-->
                <xsl:apply-templates select="$mesPatients"/>
            </body>
        </html>
    </xsl:template>

    <!--  un patient : nom, adresse, soins et bouton Facture -->
    <xsl:template match="med:patient">
        <h2><xsl:value-of select="concat(med:prénom, ' ', med:nom)"/></h2>

        <xsl:apply-templates select="med:adresse"/>

        <!-- les soins des visites de cette infirmiere -->
        <ul>
            <xsl:apply-templates select="med:visite[@intervenant = $destinedId]/med:acte"/>
        </ul>

        <!-- les identifiants des actes-->
        <xsl:variable name="listeActes">
            <xsl:for-each select="med:visite[@intervenant = $destinedId]/med:acte">
                <xsl:value-of select="@id"/>
                <xsl:if test="position() != last()">
                    <xsl:text> </xsl:text>
                </xsl:if>
            </xsl:for-each>
        </xsl:variable>

        <!--le bouton Facture -->
        <xsl:element name="button">
            <xsl:attribute name="onclick">
                openFacture('<xsl:value-of select="med:prénom"/>',
                            '<xsl:value-of select="med:nom"/>',
                            '<xsl:value-of select="$listeActes"/>')
            </xsl:attribute>
            Facture
        </xsl:element>
    </xsl:template>

    <!-- l'adresse mise en forme-->
    <xsl:template match="med:adresse">
        <p>
            <xsl:if test="med:étage">étage <xsl:value-of select="med:étage"/>, </xsl:if>
            <xsl:if test="med:numéro">
                <xsl:value-of select="med:numéro"/>
                <xsl:text> </xsl:text>
            </xsl:if>
            <xsl:value-of select="med:rue"/>
            <br/>
            <xsl:value-of select="concat(med:codePostal, ' ', med:ville)"/>
        </p>
    </xsl:template>

    <!--  un soin -->
    <xsl:template match="med:acte">
        <xsl:variable name="id" select="@id"/>
        <li><xsl:value-of select="$actes/act:actes/act:acte[@id = $id]"/></li>
    </xsl:template>

</xsl:stylesheet>