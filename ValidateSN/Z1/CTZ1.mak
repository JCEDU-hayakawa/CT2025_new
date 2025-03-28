# Microsoft Developer Studio Generated NMAKE File, Based on CTZ1.dsp
!IF "$(CFG)" == ""
CFG=CTZ1 - Win32 Debug
!MESSAGE 構成が指定されていません。ﾃﾞﾌｫﾙﾄの CTZ1 - Win32 Debug を設定します。
!ENDIF 

!IF "$(CFG)" != "CTZ1 - Win32 Release" && "$(CFG)" != "CTZ1 - Win32 Debug"
!MESSAGE 指定された ﾋﾞﾙﾄﾞ ﾓｰﾄﾞ "$(CFG)" は正しくありません。
!MESSAGE NMAKE の実行時に構成を指定できます
!MESSAGE ｺﾏﾝﾄﾞ ﾗｲﾝ上でﾏｸﾛの設定を定義します。例:
!MESSAGE 
!MESSAGE NMAKE /f "CTZ1.mak" CFG="CTZ1 - Win32 Debug"
!MESSAGE 
!MESSAGE 選択可能なﾋﾞﾙﾄﾞ ﾓｰﾄﾞ:
!MESSAGE 
!MESSAGE "CTZ1 - Win32 Release" ("Win32 (x86) Dynamic-Link Library" 用)
!MESSAGE "CTZ1 - Win32 Debug" ("Win32 (x86) Dynamic-Link Library" 用)
!MESSAGE 
!ERROR 無効な構成が指定されています。
!ENDIF 

!IF "$(OS)" == "Windows_NT"
NULL=
!ELSE 
NULL=nul
!ENDIF 

!IF  "$(CFG)" == "CTZ1 - Win32 Release"

OUTDIR=.\Release
INTDIR=.\Release
# Begin Custom Macros
OutDir=.\Release
# End Custom Macros

ALL : "$(OUTDIR)\ValidateSNCTZ1.dll"


CLEAN :
	-@erase "$(INTDIR)\StdAfx.obj"
	-@erase "$(INTDIR)\vc60.idb"
	-@erase "$(INTDIR)\CTZ1.obj"
	-@erase "$(INTDIR)\CTZ1.pch"
	-@erase "$(OUTDIR)\ValidateSNCTZ1.dll"
	-@erase "$(OUTDIR)\ValidateSNCTZ1.exp"
	-@erase "$(OUTDIR)\ValidateSNCTZ1.lib"

"$(OUTDIR)" :
    if not exist "$(OUTDIR)/$(NULL)" mkdir "$(OUTDIR)"

CPP=cl.exe
CPP_PROJ=/nologo /MT /W3 /GX /O2 /D "WIN32" /D "NDEBUG" /D "_WINDOWS" /D "_MBCS" /D "_USRDLL" /D "CTZ1_EXPORTS" /Fp"$(INTDIR)\CTZ1.pch" /Yu"stdafx.h" /Fo"$(INTDIR)\\" /Fd"$(INTDIR)\\" /FD /c 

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
BSC32_FLAGS=/nologo /o"$(OUTDIR)\CTZ1.bsc" 
BSC32_SBRS= \
	
LINK32=link.exe
LINK32_FLAGS=kernel32.lib user32.lib gdi32.lib winspool.lib comdlg32.lib advapi32.lib shell32.lib ole32.lib oleaut32.lib uuid.lib odbc32.lib odbccp32.lib /nologo /dll /incremental:no /pdb:"$(OUTDIR)\ValidateSNCTZ1.pdb" /machine:I386 /def:".\CTZ1.def" /out:"$(OUTDIR)\ValidateSNCTZ1.dll" /implib:"$(OUTDIR)\ValidateSNCTZ1.lib" 
DEF_FILE= \
	".\CTZ1.def"
LINK32_OBJS= \
	"$(INTDIR)\CTZ1.obj" \
	"$(INTDIR)\StdAfx.obj"

"$(OUTDIR)\ValidateSNCTZ1.dll" : "$(OUTDIR)" $(DEF_FILE) $(LINK32_OBJS)
    $(LINK32) @<<
  $(LINK32_FLAGS) $(LINK32_OBJS)
<<

!ELSEIF  "$(CFG)" == "CTZ1 - Win32 Debug"

OUTDIR=.\Debug
INTDIR=.\Debug
# Begin Custom Macros
OutDir=.\Debug
# End Custom Macros

ALL : "$(OUTDIR)\ValidateSNCTZ1.dll"


CLEAN :
	-@erase "$(INTDIR)\StdAfx.obj"
	-@erase "$(INTDIR)\vc60.idb"
	-@erase "$(INTDIR)\vc60.pdb"
	-@erase "$(INTDIR)\CTZ1.obj"
	-@erase "$(INTDIR)\CTZ1.pch"
	-@erase "$(OUTDIR)\ValidateSNCTZ1.dll"
	-@erase "$(OUTDIR)\ValidateSNCTZ1.exp"
	-@erase "$(OUTDIR)\ValidateSNCTZ1.ilk"
	-@erase "$(OUTDIR)\ValidateSNCTZ1.lib"
	-@erase "$(OUTDIR)\ValidateSNCTZ1.pdb"

"$(OUTDIR)" :
    if not exist "$(OUTDIR)/$(NULL)" mkdir "$(OUTDIR)"

CPP=cl.exe
CPP_PROJ=/nologo /MTd /W3 /Gm /GX /ZI /Od /D "WIN32" /D "_DEBUG" /D "_WINDOWS" /D "_MBCS" /D "_USRDLL" /D "CTZ1_EXPORTS" /Fp"$(INTDIR)\CTZ1.pch" /Yu"stdafx.h" /Fo"$(INTDIR)\\" /Fd"$(INTDIR)\\" /FD /GZ /c 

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
BSC32_FLAGS=/nologo /o"$(OUTDIR)\CTZ1.bsc" 
BSC32_SBRS= \
	
LINK32=link.exe
LINK32_FLAGS=kernel32.lib user32.lib gdi32.lib winspool.lib comdlg32.lib advapi32.lib shell32.lib ole32.lib oleaut32.lib uuid.lib odbc32.lib odbccp32.lib /nologo /dll /incremental:yes /pdb:"$(OUTDIR)\ValidateSNCTZ1.pdb" /debug /machine:I386 /def:".\CTZ1.def" /out:"$(OUTDIR)\ValidateSNCTZ1.dll" /implib:"$(OUTDIR)\ValidateSNCTZ1.lib" /pdbtype:sept 
DEF_FILE= \
	".\CTZ1.def"
LINK32_OBJS= \
	"$(INTDIR)\CTZ1.obj" \
	"$(INTDIR)\StdAfx.obj"

"$(OUTDIR)\ValidateSNCTZ1.dll" : "$(OUTDIR)" $(DEF_FILE) $(LINK32_OBJS)
    $(LINK32) @<<
  $(LINK32_FLAGS) $(LINK32_OBJS)
<<

!ENDIF 


!IF "$(NO_EXTERNAL_DEPS)" != "1"
!IF EXISTS("CTZ1.dep")
!INCLUDE "CTZ1.dep"
!ELSE 
!MESSAGE Warning: cannot find "CTZ1.dep"
!ENDIF 
!ENDIF 


!IF "$(CFG)" == "CTZ1 - Win32 Release" || "$(CFG)" == "CTZ1 - Win32 Debug"
SOURCE=.\StdAfx.cpp

!IF  "$(CFG)" == "CTZ1 - Win32 Release"

CPP_SWITCHES=/nologo /MT /W3 /GX /O2 /D "WIN32" /D "NDEBUG" /D "_WINDOWS" /D "_MBCS" /D "_USRDLL" /D "CTZ1_EXPORTS" /Fp"$(INTDIR)\CTZ1.pch" /Yc"stdafx.h" /Fo"$(INTDIR)\\" /Fd"$(INTDIR)\\" /FD /c 

"$(INTDIR)\StdAfx.obj"	"$(INTDIR)\CTZ1.pch" : $(SOURCE) "$(INTDIR)"
	$(CPP) @<<
  $(CPP_SWITCHES) $(SOURCE)
<<


!ELSEIF  "$(CFG)" == "CTZ1 - Win32 Debug"

CPP_SWITCHES=/nologo /MTd /W3 /Gm /GX /ZI /Od /D "WIN32" /D "_DEBUG" /D "_WINDOWS" /D "_MBCS" /D "_USRDLL" /D "CTZ1_EXPORTS" /Fp"$(INTDIR)\CTZ1.pch" /Yc"stdafx.h" /Fo"$(INTDIR)\\" /Fd"$(INTDIR)\\" /FD /GZ /c 

"$(INTDIR)\StdAfx.obj"	"$(INTDIR)\CTZ1.pch" : $(SOURCE) "$(INTDIR)"
	$(CPP) @<<
  $(CPP_SWITCHES) $(SOURCE)
<<


!ENDIF 

SOURCE=.\CTZ1.cpp

"$(INTDIR)\CTZ1.obj" : $(SOURCE) "$(INTDIR)" "$(INTDIR)\CTZ1.pch"



!ENDIF 

