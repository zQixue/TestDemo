# !/usr/bin/python
# -*- coding: UTF-8 -*-

import shutil
import os,stat
from os import path
import sys
import io
import math
import re
import json
import svn.remote
import svn.local

##################################################################################
# 路径设置
##################################################################################

# WWISE 工程 svn 地址
WWISE_SVN_ADDRESS = "https://192.168.40.221:8833/svn/mlwwise/trunk/moba"

# WWISE 工程本地位置，包含 .wproj 的文件夹
WWISE_PROJECT_PATH = "G:/autobuild/Android-trunk/MLWwise/moba"

# export path
EXPORT_PATH = "G:/autobuild/Android-trunk/mobaclient-trunk/Assets/Audio"


#wct path
WCT_PATH = "G:/autobuild/Android-trunk/mobaclient-trunk/Tools/octopus/wct.exe"
# rootPath = os.path.dirname(__file__)
def IsProjectChanged():

	if not os.path.exists(WWISE_PROJECT_PATH):		
		os.makedirs(WWISE_PROJECT_PATH, mode=0o777)
		r = svn.remote.RemoteClient(WWISE_SVN_ADDRESS)
		r.checkout(WWISE_PROJECT_PATH)

	r = svn.local.LocalClient(EXPORT_PATH)
	r.update()

	r = svn.local.LocalClient(WWISE_PROJECT_PATH)
	r.update()

	
	last = None
	if os.path.exists("%s/last.json"%WWISE_PROJECT_PATH):
		fileR = open("%s/last.json"%WWISE_PROJECT_PATH, mode='r')
		jsonLastStr = fileR.read()
		last = json.loads(jsonLastStr)
		# print(last)
		fileR.close()

	info = r.info()
	info['commit_date'] = str(info['commit_date'])
	info['commit/date'] = str(info['commit/date'])
	# print(info)
	jsonStr = json.dumps(info,indent=4)
	file = open("%s/last.json"%WWISE_PROJECT_PATH, mode='w')
	file.write(jsonStr)
	file.close()
	if last != None:
		print("--- last version :%s"%last['commit_revision'])
	print("--- now  version :%s"%info['commit_revision'])
	return last == None or last['commit_revision'] != info['commit_revision']
	# l = svn.local.LocalClient(WWISE_PROJECT_PATH)
	# content = l.cat('test_file')
	# print(content)
def commitWWise(workPath):
	r = svn.local.LocalClient(workPath)
	sts = r.status()	
	hasChange = False
	for st in sts :
		print(st)
		fPath = st.name
		if st.type_raw_name == 'missing':
			# r.remove(fPath)
			os.system("svn del %s"%fPath)
			hasChange = True
			pass
		elif st.type_raw_name == 'unversioned':
			r.add(fPath)
			hasChange = True
		elif st.type_raw_name == 'modified':			
			hasChange = True		

	r.commit("wwise auto build commit.")
	print("--- commit done! %s"% workPath)


# -------------- main --------------
if __name__ == '__main__':
	print("--- try init local info , plz wait!")
	exePath = "%s -c init" % WCT_PATH #"%s/../wct.exe"%rootPath
	os.system(exePath)
	changed = IsProjectChanged()
	if changed :
		print("--- try export soundbank , plz wait!")
		exePath = "%s -c bbnk" % WCT_PATH #"%s/../wct.exe"%rootPath
		os.system(exePath)
		print("--- export done!")
		# commitWWise(WWISE_PROJECT_PATH)
		commitWWise(EXPORT_PATH)
		pass
	else:
		print("--- without change , done!")
