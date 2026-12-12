<?xml version="1.0" encoding="UTF-8"?>

<xsl:stylesheet
    xmlns:xsl="http://www.w3.org/1999/XSL/Transform"
    version="1.0">

    <xsl:output method="html"/>

    <xsl:template match="/">
        <html>
            <head>
                <meta http-equiv="Content-Type" content="text/html; charset=UTF-8"/>
                <title>Fiche patient</title>
                <link rel="stylesheet" href="../css/pagePatient.css"/>
            </head>
            <body>
                <xsl:apply-templates select="patient"/>
            </body>
        </html>
    </xsl:template>

    <!-- le patient-->
    <xsl:template match="patient">
        <h1>Fiche de <xsl:value-of select="concat(prénom, ' ', nom)"/></h1>

        <h2>État civil</h2>
        <p>
            Sexe : <xsl:value-of select="sexe"/><br/>
            Né(e) le : <xsl:value-of select="naissance"/><br/>
            Numéro de sécurité sociale : <xsl:value-of select="numéroSS"/>
        </p>

        <h2>Adresse</h2>
        <xsl:apply-templates select="adresse"/>

        <h2>Vos rendez-vous</h2>
        <p>Vous avez <xsl:value-of select="count(visite)"/> visite(s) prévue(s)</p>
        <xsl:apply-templates select="visite"/>
    </xsl:template>

    <!--l'adresse -->
    <xsl:template match="adresse">
        <p>
            <xsl:if test="étage">étage <xsl:value-of select="étage"/>, </xsl:if>
            <xsl:if test="numéro">
                <xsl:value-of select="numéro"/>
                <xsl:text> </xsl:text>
            </xsl:if>
            <xsl:value-of select="rue"/>
            <br/>
            <xsl:value-of select="concat(codePostal, ' ', ville)"/>
        </p>
    </xsl:template>

    <!--une visite-->
    <xsl:template match="visite">
        <h3>Visite du <xsl:value-of select="@date"/></h3>
        <p>
            Infirmier(e) :
            <xsl:choose>
                <xsl:when test="intervenant">
                    <xsl:value-of select="concat(intervenant/prénom, ' ', intervenant/nom)"/>
                </xsl:when>
                <xsl:otherwise>pas encore choisie</xsl:otherwise>
            </xsl:choose>
        </p>
        <ul>
            <xsl:apply-templates select="acte"/>
        </ul>
    </xsl:template>

    <!--  un soin -->
    <xsl:template match="acte">
        <li><xsl:value-of select="."/></li>
    </xsl:template>

</xsl:stylesheet>