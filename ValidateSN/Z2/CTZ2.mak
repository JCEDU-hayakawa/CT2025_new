# Microsoft Developer Studio Generated NMAKE File, Based on CTZ2.dsp
!IF "$(CFG)" == ""
CFG=CTZ2 - Win32 Debug
!MESSAGE 構成が指定されていません。ﾃﾞﾌｫﾙﾄの CTZ2 - Win32 Debug を設定します。
!ENDIF 

!IF "$(CFG)" != "CTZ2 - Win32 Release" && "$(CFG)" != "CTZ2 - Win32 Debug"
!MESSAGE 指定された ﾋﾞﾙﾄﾞ ﾓｰﾄﾞ "$(CFG)" は正しくありません。
!MESSAGE NMAKE の実行時に構成を指定できます
!MESSAGE ｺﾏﾝﾄﾞ ﾗｲﾝ上でﾏｸﾛの設定を定義します。例:
!MESSAGE 
!MESSAGE NMAKE /f "CTZ2.mak" CFG="CTZ2 - Win32 Debug"
!MESSAGE 
!MESSAGE 選択可能なﾋﾞﾙﾄﾞ ﾓｰﾄﾞ:
!MESSAGE 
!MESSAGE "CTZ2 - Win32 Release" ("Win32 (x86) Dynamic-Link Library" 用)
!MESSAGE "CTZ2 - Win32 Debug" ("Win32 (x86) Dynamic-Link Library" 用)
!MESSAGE 
!ERROR 無効な構成が指定されています。
!ENDIF 

!IF "$(OS)" == "Windows_NT"
NULL=
!ELSE 
NULL=nul
!ENDIF 

!IF  "$(CFG)" == "CTZ2 - Win32 Release"

OUTDIR=.\Release
INTDIR=.\Release
# Begin Custom Macros
OutDir=.\Release
# End Custom Macros

ALL : "$(OUTDIR)\ValidateSNCTZ2.dll"


CLEAN :
	-@erase "$(INTDIR)\StdAfx.obj"
	-@erase "$(INTDIR)\vc60.idb"
	-@erase "$(INTDIR)\CTZ2.obj"
	-@erase "$(INTDIR)\CTZ2.pch"
	-@erase "$(OUTDIR)\ValidateSNCTZ2.dll"
	-@erase "$(OUTDIR)\ValidateSNCTZ2.exp"
	-@erase "$(OUTDIR)\ValidateSNCTZ2.lib"

"$(OUTDIR)" :
    if not exist "$(OUTDIR)/$(NULL)" mkdir "$(OUTDIR)"

CPP=cl.exe
CPP_PROJ=/nologo /MT /W3 /GX /O2 /D "WIN32" /D "NDEBUG" /D "_WINDOWS" /D "_MBCS" /D "_USRDLL" /D "CTZ2_EXPORTS" /Fp"$(INTDIR)\CTZ2.pch" /Yu"stdafx.h" /Fo"$(INTDIR)\\" /Fd"$(INTDIR)\\" /FD /c 

.c{$(INTDIR)}.obj::
   $(CPP) @<<
   $(CPP_PROJ) $< 
<<

.cpp{$(INTDIR)}.obj::
   $(CPP) @<<
   $(CPP_PROJ) $< 
<<

.cxx{$(INTDIR)}.obj::
   $(CPP) @<<
   $(CPP_PROJ) $< 
<<

.c{$(INTDIR)}.sbr::
   $(CPP) @<<
   $(CPP_PROJ) $< 
<<

.cpp{$(INTDIR)}.sbr::
   $(CPP) @<<
   $(CPP_PROJ) $< 
<<

.cxx{$(INTDIR)}.sbr::
   $(CPP) @<<
   $(CPP_PROJ) $< 
<<

MTL=midl.exe
MTL_PROJ=/nologo /D "NDEBUG" /mktyplib203 /win32 
RSC=rc.exe
BSC32=bscmake.exe
BSC32_FLAGS=/nologo /o"$(OUTDIR)\CTZ2.bsc" 
BSC32_SBRS= \
	
LINK32=link.exe
LINK32_FLAGS=kernel32.lib user32.lib gdi32.lib winspool.lib comdlg32.lib advapi32.lib shell32.lib ole32.lib oleaut32.lib uuid.lib odbc32.lib odbccp32.lib /nologo /dll /incremental:no /pdb:"$(OUTDIR)\ValidateSNCTZ2.pdb" /machine:I386 /def:".\CTZ2.def" /out:"$(OUTDIR)\ValidateSNCTZ2.dll" /implib:"$(OUTDIR)\ValidateSNCTZ2.lib" 
DEF_FILE= \
	".\CTZ2.def"
LINK32_OBJS= \
	"$(INTDIR)\CTZ2.obj" \
	"$(INTDIR)\StdAfx.obj"

"$(OUTDIR)\ValidateSNCTZ2.dll" : "$(OUTDIR)" $(DEF_FILE) $(LINK32_OBJS)
    $(LINK32) @<<
  $(LINK32_FLAGS) $(LINK32_OBJS)
<<

!ELSEIF  "$(CFG)" == "CTZ2 - Win32 Debug"

OUTDIR=.\Debug
INTDIR=.\Debug
# Begin Custom Macros
OutDir=.\Debug
# End Custom Macros

ALL : "$(OUTDIR)\ValidateSNCTZ2.dll"


CLEAN :
	-@erase "$(INTDIR)\StdAfx.obj"
	-@erase "$(INTDIR)\vc60.idb"
	-@erase "$(INTDIR)\vc60.pdb"
	-@erase "$(INTDIR)\CTZ2.obj"
	-@erase "$(INTDIR)\CTZ2.pch"
	-@erase "$(OUTDIR)\ValidateSNCTZ2.dll"
	-@erase "$(OUTDIR)\ValidateSNCTZ2.exp"
	-@erase "$(OUTDIR)\ValidateSNCTZ2.ilk"
	-@erase "$(OUTDIR)\ValidateSNCTZ2.lib"
	-@erase "$(OUTDIR)\ValidateSNCTZ2.pdb"

"$(OUTDIR)" :
    if not exist "$(OUTDIR)/$(NULL)" mkdir "$(OUTDIR)"

CPP=cl.exe
CPP_PROJ=/nologo /MTd /W3 /Gm /GX /ZI /Od /D "WIN32" /D "_DEBUG" /D "_WINDOWS" /D "_MBCS" /D "_USRDLL" /D "CTZ2_EXPORTS" /Fp"$(INTDIR)\CTZ2.pch" /Yu"stdafx.h" /Fo"$(INTDIR)\\" /Fd"$(INTDIR)\\" /FD /GZ /c 

.c{$(INTDIR)}.obj::
   $(CPP) @<<
   $(CPP_PROJ) $< 
<<

.cpp{$(INTDIR)}.obj::
   $(CPP) @<<
   $(CPP_PROJ) $< 
<<

.cxx{$(INTDIR)}.obj::
   $(CPP) @<<
   $(CPP_PROJ) $< 
<<

.c{$(INTDIR)}.sbr::
   $(CPP) @<<
   $(CPP_PROJ) $< 
<<

.cpp{$(INTDIR)}.sbr::
   $(CPP) @<<
   $(CPP_PROJ) $< 
<<

.cxx{$(INTDIR)}.sbr::
   $(CPP) @<<
   $(CPP_PROJ) $< 
<<

MTL=midl.exe
MTL_PROJ=/nologo /D "_DEBUG" /mktyplib203 /win32 
RSC=rc.exe
BSC32=bscmake.exe
BSC32_FLAGS=/nologo /o"$(OUTDIR)\CTZ2.bsc" 
BSC32_SBRS= \
	
LINK32=link.exe
LINK32_FLAGS=kernel32.lib user32.lib gdi32.lib winspool.lib comdlg32.lib advapi32.lib shell32.lib ole32.lib oleaut32.lib uuid.lib odbc32.lib odbccp32.lib /nologo /dll /incremental:yes /pdb:"$(OUTDIR)\ValidateSNCTZ2.pdb" /debug /machine:I386 /def:".\CTZ2.def" /out:"$(OUTDIR)\ValidateSNCTZ2.dll" /implib:"$(OUTDIR)\ValidateSNCTZ2.lib" /pdbtype:sept 
DEF_FILE= \
	".\CTZ2.def"
LINK32_OBJS= \
	"$(INTDIR)\CTZ2.obj" \
	"$(INTDIR)\StdAfx.obj"

"$(OUTDIR)\ValidateSNCTZ2.dll" : "$(OUTDIR)" $(DEF_FILE) $(LINK32_OBJS)
    $(LINK32) @<<
  $(LINK32_FLAGS) $(LINK32_OBJS)
<<

!ENDIF 


!IF "$(NO_EXTERNAL_DEPS)" != "1"
!IF EXISTS("CTZ2.dep")
!INCLUDE "CTZ2.dep"
!ELSE 
!MESSAGE Warning: cannot find "CTZ2.dep"
!ENDIF 
!ENDIF 


!IF "$(CFG)" == "CTZ2 - Win32 Release" || "$(CFG)" == "CTZ2 - Win32 Debug"
SOURCE=.\StdAfx.cpp

!IF  "$(CFG)" == "CTZ2 - Win32 Release"

CPP_SWITCHES=/nologo /MT /W3 /GX /O2 /D "WIN32" /D "NDEBUG" /D "_WINDOWS" /D "_MBCS" /D "_USRDLL" /D "CTZ2_EXPORTS" /Fp"$(INTDIR)\CTZ2.pch" /Yc"stdafx.h" /Fo"$(INTDIR)\\" /Fd"$(INTDIR)\\" /FD /c 

"$(INTDIR)\StdAfx.obj"	"$(INTDIR)\CTZ2.pch" : $(SOURCE) "$(INTDIR)"
	$(CPP) @<<
  $(CPP_SWITCHES) $(SOURCE)
<<


!ELSEIF  "$(CFG)" == "CTZ2 - Win32 Debug"

CPP_SWITCHES=/nologo /MTd /W3 /Gm /GX /ZI /Od /D "WIN32" /D "_DEBUG" /D "_WINDOWS" /D "_MBCS" /D "_USRDLL" /D "CTZ2_EXPORTS" /Fp"$(INTDIR)\CTZ2.pch" /Yc"stdafx.h" /Fo"$(INTDIR)\\" /Fd"$(INTDIR)\\" /FD /GZ /c 

"$(INTDIR)\StdAfx.obj"	"$(INTDIR)\CTZ2.pch" : $(SOURCE) "$(INTDIR)"
	$(CPP) @<<
  $(CPP_SWITCHES) $(SOURCE)
<<


!ENDIF 

SOURCE=.\CTZ2.cpp

"$(INTDIR)\CTZ2.obj" : $(SOURCE) "$(INTDIR)" "$(INTDIR)\CTZ2.pch"



!ENDIF 

